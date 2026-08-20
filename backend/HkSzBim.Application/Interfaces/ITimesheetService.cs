using HkSzBim.Application.DTOs;

namespace HkSzBim.Application.Interfaces;

public interface ITimesheetService
{
    Task<List<TimesheetDto>> QueryAsync(Guid? userId, int? projectId, DateTime? from, DateTime? to, CancellationToken ct = default);
    Task<TimesheetDto> CreateAsync(Guid userId, CreateTimesheetRequest request, CancellationToken ct = default);
}