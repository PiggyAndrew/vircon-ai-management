using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace HkSzBim.Infrastructure.Services;

public class OrderSyncService : IOrderSyncService
{
    private readonly HkSzBimDbContext _db;
    private readonly ILarkApiClient _lark;
    private readonly ILogger<OrderSyncService> _logger;

    public OrderSyncService(HkSzBimDbContext db, ILarkApiClient lark, ILogger<OrderSyncService> logger)
    {
        _db = db;
        _lark = lark;
        _logger = logger;
    }

    public async Task<OrderSyncResultDto> SyncAsync(CancellationToken ct = default)
    {
        var result = new OrderSyncResultDto { SyncedAt = DateTime.UtcNow, Mock = _lark.IsMock };

        try
        {
            var orders = await _lark.FetchOrdersAsync(ct);
            var projectSet = new HashSet<string>(
                await _db.Projects.Select(p => p.Identifier).ToListAsync(ct),
                StringComparer.Ordinal);

            foreach (var order in orders)
            {
                if (!projectSet.Contains(order.ProjectCode))
                {
                    result.Unmatched++;
                    _logger.LogWarning(
                        "飞书订单 {OrderCode}/{PhaseName} 未匹配本系统项目 {ProjectCode}，仍保留镜像数据",
                        order.OrderCode, order.PhaseName, order.ProjectCode);
                }

                var existing = await _db.OrderSyncs.FirstOrDefaultAsync(
                    x => x.OrderCode == order.OrderCode && x.PhaseName == order.PhaseName, ct);

                if (existing is null)
                {
                    _db.OrderSyncs.Add(new OrderSync
                    {
                        OrderCode = order.OrderCode,
                        ProjectCode = order.ProjectCode,
                        PhaseName = order.PhaseName,
                        Amount = order.Amount,
                        PaymentStatus = order.PaymentStatus,
                        DueDate = order.DueDate,
                        SyncedAt = result.SyncedAt
                    });
                    result.Inserted++;
                }
                else
                {
                    existing.ProjectCode = order.ProjectCode;
                    existing.Amount = order.Amount;
                    existing.PaymentStatus = order.PaymentStatus;
                    existing.DueDate = order.DueDate;
                    existing.SyncedAt = result.SyncedAt;
                    result.Updated++;
                }
            }

            await _db.SaveChangesAsync(ct);
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "飞书订单同步失败，已降级：保留上次同步数据，不阻塞主流程");
        }

        return result;
    }
}