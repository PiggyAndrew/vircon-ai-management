using System.Security.Claims;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

/// <summary>时间追踪（对齐统一契约 §6：GET/POST /api/time_entries；GET /api/time_entries/spent_time）。</summary>
[Route("api/time_entries")]
[Authorize]
public class TimeEntriesController : ApiControllerBase
{
    private readonly ITimeEntryService _timeEntries;
    private readonly IProjectService _projects;

    public TimeEntriesController(ITimeEntryService timeEntries, IProjectService projects) { _timeEntries = timeEntries; _projects = projects; }

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int? workPackageId,
        [FromQuery] int? projectId,
        [FromQuery] Guid? userId,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to)
    {
        var gate = await RequireModuleAsync(_projects, projectId, ProjectModules.Costs);
        if (gate is not null) return gate;
        try
        {
            var query = new TimeEntryListQuery { WorkPackageId = workPackageId, ProjectId = projectId, UserId = userId, From = from, To = to };
            return Ok(await _timeEntries.QueryAsync(query));
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("spent_time")]
    public async Task<IActionResult> SpentTime(
        [FromQuery] int? workPackageId,
        [FromQuery] int? projectId,
        [FromQuery] Guid? userId)
    {
        var gate = await RequireModuleAsync(_projects, projectId, ProjectModules.Costs);
        if (gate is not null) return gate;
        try
        {
            var query = new TimeEntryListQuery { WorkPackageId = workPackageId, ProjectId = projectId, UserId = userId };
            return Ok(await _timeEntries.SpentTimeAsync(query));
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateTimeEntryRequest request)
    {
        var gate = await RequireModuleAsync(_projects, request.ProjectId, ProjectModules.Costs);
        if (gate is not null) return gate;
        try { return Ok(await _timeEntries.CreateAsync(request, CurrentUserId())); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _timeEntries.DeleteAsync(id);
            return NoContent();
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    private Guid CurrentUserId()
    {
        var v = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(v, out var id) ? id : Guid.Empty;
    }
}