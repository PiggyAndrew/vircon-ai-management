using HkSzBim.Application.Interfaces;
using Microsoft.Extensions.Logging;

namespace HkSzBim.Infrastructure.Jobs;

public class OrderSyncJob
{
    private readonly IOrderSyncService _service;
    private readonly ILogger<OrderSyncJob> _logger;

    public OrderSyncJob(IOrderSyncService service, ILogger<OrderSyncJob> logger)
    {
        _service = service;
        _logger = logger;
    }

    public async Task SyncOrdersAsync()
    {
        var result = await _service.SyncAsync();
        _logger.LogInformation(
            "订单同步完成：Inserted={Inserted} Updated={Updated} Unmatched={Unmatched} Mock={Mock}",
            result.Inserted, result.Updated, result.Unmatched, result.Mock);
    }
}