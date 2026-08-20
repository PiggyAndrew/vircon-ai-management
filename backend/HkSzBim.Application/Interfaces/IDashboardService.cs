using HkSzBim.Application.DTOs;

namespace HkSzBim.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardOverviewDto> GetOverviewAsync(Guid? userId, string role, CancellationToken ct = default);
}