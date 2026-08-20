using HkSzBim.Application.DTOs;

namespace HkSzBim.Application.Interfaces;

public interface IReportsService
{
    Task<MonthlyReportDto> GetMonthlyAsync(int year, int month, CancellationToken ct = default);
}