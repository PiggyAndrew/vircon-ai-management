using System.Security.Claims;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

/// <summary>工作包（对齐统一契约 §6：GET/POST /api/work_packages ...）。</summary>
[Route("api/work_packages")]
[Authorize]
public class WorkPackagesController : ApiControllerBase
{
    private readonly IWorkPackageService _workPackages;

    public WorkPackagesController(IWorkPackageService workPackages) => _workPackages = workPackages;

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int? projectId,
        [FromQuery] int? typeId,
        [FromQuery] int? statusId,
        [FromQuery] Guid? assigneeId,
        [FromQuery] int? parentId,
        [FromQuery] int? versionId,
        [FromQuery] string? search)
    {
        try
        {
            var query = new WorkPackageListQuery
            {
                ProjectId = projectId,
                TypeId = typeId,
                StatusId = statusId,
                AssigneeId = assigneeId,
                ParentId = parentId,
                VersionId = versionId,
                Search = search
            };
            return Ok(await _workPackages.ListAsync(query));
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        try
        {
            var result = await _workPackages.GetAsync(id);
            if (result is null) return NotFound(new { error = new { code = 404, message = "工作包不存在" } });
            return Ok(result);
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateWorkPackageRequest request)
    {
        try { return Ok(await _workPackages.CreateAsync(request, CurrentUserId())); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateWorkPackageRequest request)
    {
        try { return Ok(await _workPackages.UpdateAsync(id, request, CurrentUserId())); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _workPackages.DeleteAsync(id, CurrentUserId());
            return NoContent();
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] UpdateWorkPackageStatusRequest request)
    {
        try { return Ok(await _workPackages.ChangeStatusAsync(id, request.StatusId, CurrentUserId())); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("{id:int}/allowed_statuses")]
    public async Task<IActionResult> AllowedStatuses(int id)
    {
        try { return Ok(await _workPackages.GetAllowedNextStatusesAsync(id)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("{id:int}/assignee")]
    public async Task<IActionResult> Assign(int id, [FromBody] AssignWorkPackageRequest request)
    {
        try { return Ok(await _workPackages.AssignAsync(id, request.AssigneeId, CurrentUserId())); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("{id:int}/responsible")]
    public async Task<IActionResult> SetResponsible(int id, [FromBody] SetWorkPackageResponsibleRequest request)
    {
        try { return Ok(await _workPackages.SetResponsibleAsync(id, request.ResponsibleId, CurrentUserId())); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("{id:int}/custom_values")]
    public async Task<IActionResult> UpdateCustomValues(int id, [FromBody] UpdateCustomValuesRequest request)
    {
        try { return Ok(await _workPackages.UpdateCustomValuesAsync(id, request, CurrentUserId())); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost("{id:int}/watch")]
    public async Task<IActionResult> ToggleWatch(int id)
    {
        try { return Ok(await _workPackages.ToggleWatcherAsync(id, CurrentUserId())); }
        catch (BusinessException ex) { return Error(ex); }
    }

    // ---- 关系 ----
    [HttpGet("{id:int}/relations")]
    public async Task<IActionResult> ListRelations(int id)
    {
        try { return Ok(await _workPackages.ListRelationsAsync(id)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost("{id:int}/relations")]
    public async Task<IActionResult> AddRelation(int id, [FromBody] CreateWorkPackageRelationRequest request)
    {
        try { return Ok(await _workPackages.AddRelationAsync(id, request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpDelete("{id:int}/relations/{relationId:int}")]
    public async Task<IActionResult> DeleteRelation(int id, int relationId)
    {
        try
        {
            await _workPackages.DeleteRelationAsync(id, relationId);
            return NoContent();
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    // ---- 评论 / 活动 ----
    [HttpGet("{id:int}/journals")]
    public async Task<IActionResult> ListJournals(int id)
    {
        try { return Ok(await _workPackages.ListJournalsAsync(id)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost("{id:int}/journals")]
    public async Task<IActionResult> AddComment(int id, [FromBody] CreateJournalRequest request)
    {
        try
        {
            var note = request.Note ?? request.Details ?? string.Empty;
            return Ok(await _workPackages.AddCommentAsync(id, note, CurrentUserId()));
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    // ---- 视图 ----
    [HttpGet("board")]
    public async Task<IActionResult> Board([FromQuery] int? projectId)
    {
        try { return Ok(await _workPackages.GetBoardAsync(projectId)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("gantt")]
    public async Task<IActionResult> Gantt([FromQuery] int? projectId)
    {
        try { return Ok(await _workPackages.GetGanttAsync(projectId)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    private Guid CurrentUserId()
    {
        var v = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(v, out var id) ? id : Guid.Empty;
    }
}