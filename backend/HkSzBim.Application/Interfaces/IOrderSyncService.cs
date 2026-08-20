using HkSzBim.Application.DTOs;

namespace HkSzBim.Application.Interfaces;

public interface IOrderSyncService
{
    Task<OrderSyncResultDto> SyncAsync(CancellationToken ct = default);
}