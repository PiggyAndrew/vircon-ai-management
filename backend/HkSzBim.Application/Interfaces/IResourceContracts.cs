using HkSzBim.Application.DTOs;

namespace HkSzBim.Application.Interfaces;

public interface IResourceMetricsService
{
    Task<ResourceMetricsDto> GetMetricsAsync(int? teamId, CancellationToken ct = default);
}
