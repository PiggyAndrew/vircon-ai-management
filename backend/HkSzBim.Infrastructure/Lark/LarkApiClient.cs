using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Enums;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HkSzBim.Infrastructure.Lark;

public class LarkApiClient : ILarkApiClient
{
    private const string TokenPath = "/auth/v3/tenant_access_token/internal";
    private const string BitableRecordsPath = "/bitable/v1/apps/{0}/tables/{1}/records";

    private readonly HttpClient _http;
    private readonly LarkSettings _settings;
    private readonly ILogger<LarkApiClient> _logger;
    private readonly SemaphoreSlim _tokenLock = new(1, 1);

    private string? _tenantToken;
    private DateTime _tokenExpiry = DateTime.MinValue;

    public bool IsMock => _settings.Mock;

    public LarkApiClient(IHttpClientFactory httpFactory, IOptions<LarkSettings> settings, ILogger<LarkApiClient> logger)
    {
        _http = httpFactory.CreateClient("Lark");
        _settings = settings.Value;
        _logger = logger;
    }

    public async Task<IReadOnlyList<LarkOrderDto>> FetchOrdersAsync(CancellationToken ct = default)
    {
        if (_settings.Mock)
        {
            _logger.LogInformation("飞书 Mock 模式：返回示例订单数据");
            return BuildMockOrders();
        }

        if (string.IsNullOrEmpty(_settings.AppToken) || string.IsNullOrEmpty(_settings.OrderTableId) || string.IsNullOrEmpty(_settings.PaymentTableId))
            throw new InvalidOperationException("飞书 AppToken/OrderTableId/PaymentTableId 未配置");

        var token = await GetTenantAccessTokenAsync(ct);
        _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", token);

        var orderRecords = await FetchAllRecordsAsync(_settings.AppToken, _settings.OrderTableId, ct);
        var paymentRecords = await FetchAllRecordsAsync(_settings.AppToken, _settings.PaymentTableId, ct);

        var orderProjectMap = new Dictionary<string, string>(StringComparer.Ordinal);
        foreach (var record in orderRecords)
        {
            var code = GetField(record, LarkFieldNames.OrderCode);
            var projectCode = GetField(record, LarkFieldNames.ProjectCode);
            if (!string.IsNullOrEmpty(code) && !string.IsNullOrEmpty(projectCode))
                orderProjectMap[code] = projectCode;
        }

        var orders = new List<LarkOrderDto>();
        foreach (var record in paymentRecords)
        {
            var orderCode = GetField(record, LarkFieldNames.OrderCode);
            var phaseName = GetField(record, LarkFieldNames.PhaseName);
            if (string.IsNullOrEmpty(orderCode) || string.IsNullOrEmpty(phaseName)) continue;

            orders.Add(new LarkOrderDto
            {
                OrderCode = orderCode,
                ProjectCode = orderProjectMap.TryGetValue(orderCode, out var pc) ? pc : string.Empty,
                PhaseName = phaseName,
                Amount = ParseAmount(GetField(record, LarkFieldNames.Amount)),
                PaymentStatus = ParsePaymentStatus(GetField(record, LarkFieldNames.PaymentStatus)),
                DueDate = ParseDate(GetField(record, LarkFieldNames.DueDate)),
                UpdatedAt = ParseDate(GetField(record, LarkFieldNames.UpdatedAt)) ?? DateTime.UtcNow
            });
        }

        return orders;
    }

    private async Task<string> GetTenantAccessTokenAsync(CancellationToken ct)
    {
        if (!string.IsNullOrEmpty(_tenantToken) && DateTime.UtcNow < _tokenExpiry)
            return _tenantToken;

        await _tokenLock.WaitAsync(ct);
        try
        {
            if (!string.IsNullOrEmpty(_tenantToken) && DateTime.UtcNow < _tokenExpiry)
                return _tenantToken;

            var body = new { app_id = _settings.AppId, app_secret = _settings.AppSecret };
            using var resp = await _http.PostAsJsonAsync(_settings.BaseUrl + TokenPath, body, ct);
            resp.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStreamAsync(ct));
            var root = doc.RootElement;
            if (!root.TryGetProperty("code", out var codeElement) || codeElement.GetInt32() != 0)
                throw new InvalidOperationException($"飞书 tenant_access_token 获取失败 code={root.GetProperty("code").GetInt32()}");

            _tenantToken = root.GetProperty("tenant_access_token").GetString();
            var expire = root.TryGetProperty("expire", out var expireElement) ? expireElement.GetInt32() : 7200;
            _tokenExpiry = DateTime.UtcNow.AddSeconds(expire - 60);
            return _tenantToken ?? string.Empty;
        }
        finally
        {
            _tokenLock.Release();
        }
    }

    private async Task<List<JsonElement>> FetchAllRecordsAsync(string appToken, string tableId, CancellationToken ct)
    {
        var records = new List<JsonElement>();
        string? pageToken = null;

        do
        {
            var url = $"{_settings.BaseUrl}{string.Format(BitableRecordsPath, appToken, tableId)}?page_size=100";
            if (!string.IsNullOrEmpty(pageToken))
                url += $"&page_token={Uri.EscapeDataString(pageToken)}";

            using var resp = await _http.GetAsync(url, ct);
            resp.EnsureSuccessStatusCode();

            using var doc = JsonDocument.Parse(await resp.Content.ReadAsStreamAsync(ct));
            var root = doc.RootElement;
            var code = root.TryGetProperty("code", out var c) ? c.GetInt32() : -1;
            if (code != 0)
            {
                var msg = root.TryGetProperty("msg", out var m) ? m.GetString() : string.Empty;
                throw new InvalidOperationException($"飞书 bitable 查询失败 code={code} msg={msg}");
            }

            if (!root.TryGetProperty("data", out var data))
                break;

            if (data.TryGetProperty("items", out var items))
            {
                foreach (var item in items.EnumerateArray())
                    records.Add(item.Clone());
            }

            var hasMore = data.TryGetProperty("has_more", out var hm) && hm.GetBoolean();
            pageToken = hasMore && data.TryGetProperty("page_token", out var pt) ? pt.GetString() : null;
        } while (!string.IsNullOrEmpty(pageToken));

        return records;
    }

    private static string GetField(JsonElement record, string fieldName)
    {
        if (!record.TryGetProperty("fields", out var fields) || !fields.TryGetProperty(fieldName, out var value))
            return string.Empty;

        switch (value.ValueKind)
        {
            case JsonValueKind.String:
                return value.GetString() ?? string.Empty;
            case JsonValueKind.Number:
                return value.GetRawText();
            case JsonValueKind.True:
                return "true";
            case JsonValueKind.False:
                return "false";
            case JsonValueKind.Array:
            {
                var first = value.EnumerateArray().FirstOrDefault();
                return first.ValueKind switch
                {
                    JsonValueKind.Undefined => string.Empty,
                    JsonValueKind.String => first.GetString() ?? string.Empty,
                    _ => first.GetRawText()
                };
            }
            default:
                return string.Empty;
        }
    }

    private static decimal ParseAmount(string raw)
    {
        if (decimal.TryParse(raw, out var d)) return d;
        if (long.TryParse(raw, out var l)) return l;
        return 0m;
    }

    private static PaymentStatus ParsePaymentStatus(string raw)
    {
        if (raw == "已收") return PaymentStatus.已收;
        if (raw == "逾期") return PaymentStatus.逾期;
        return PaymentStatus.未收;
    }

    private static DateTime? ParseDate(string raw)
    {
        if (string.IsNullOrEmpty(raw)) return null;
        if (long.TryParse(raw, out var ms) && ms > 100000000000L)
            return DateTimeOffset.FromUnixTimeMilliseconds(ms).UtcDateTime;
        if (DateTime.TryParse(raw, out var dt))
            return DateTime.SpecifyKind(dt, DateTimeKind.Utc);
        return null;
    }

    private static IReadOnlyList<LarkOrderDto> BuildMockOrders()
    {
        return new List<LarkOrderDto>
        {
            new()
            {
                OrderCode = "ORD-2026-001",
                ProjectCode = "DEMO-001",
                PhaseName = "一期打款",
                Amount = 300000m,
                PaymentStatus = PaymentStatus.已收,
                DueDate = DateTime.UtcNow.AddDays(-10),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new()
            {
                OrderCode = "ORD-2026-001",
                ProjectCode = "DEMO-001",
                PhaseName = "二期打款",
                Amount = 300000m,
                PaymentStatus = PaymentStatus.未收,
                DueDate = DateTime.UtcNow.AddDays(20),
                UpdatedAt = DateTime.UtcNow.AddDays(-1)
            },
            new()
            {
                OrderCode = "ORD-2026-002",
                ProjectCode = "DEMO-001",
                PhaseName = "竣工尾款",
                Amount = 150000m,
                PaymentStatus = PaymentStatus.未收,
                DueDate = DateTime.UtcNow.AddDays(45),
                UpdatedAt = DateTime.UtcNow.AddDays(-3)
            },
            new()
            {
                OrderCode = "ORD-2026-003",
                ProjectCode = "NOPE-999",
                PhaseName = "首期款",
                Amount = 100000m,
                PaymentStatus = PaymentStatus.逾期,
                DueDate = DateTime.UtcNow.AddDays(-5),
                UpdatedAt = DateTime.UtcNow.AddDays(-2)
            }
        };
    }
}