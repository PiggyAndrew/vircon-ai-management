using HkSzBim.Application.DTOs;

namespace HkSzBim.Application.Interfaces;

public interface ILarkApiClient
{
    bool IsMock { get; }
    Task<IReadOnlyList<LarkOrderDto>> FetchOrdersAsync(CancellationToken ct = default);
}