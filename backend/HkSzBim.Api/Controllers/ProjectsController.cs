using System.Security.Claims;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Enums;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Api.Controllers;

[Route("api/projects")]
[Authorize]
public class ProjectsController : ApiControllerBase
{
    private const string ManagerRoles = $"{Roles.CompanyAdmin},{Roles.HkManager}";

    private readonly IProjectService _projects;
    private readonly IUserAdminService _users;

    public ProjectsController(IProjectService projects, IUserAdminService users)
    {
        _projects = projects;
        _users = users;
    }

    /// <summary>项目列表。statusId 按项目状态筛；teamId 筛"该团队成员有承接任务"的项目。</summary>
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int? statusId, [FromQuery] int? teamId, [FromQuery] bool includeArchived = false)
    {
        var query = new ProjectListQuery { StatusId = statusId, TeamId = teamId, IncludeArchived = includeArchived };
        var userId = CurrentUserIdOrNull();
        var result = await _projects.ListAsync(query, userId);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var userId = CurrentUserIdOrNull();
        var result = await _projects.GetAsync(id, userId);
        if (result is null)
            return NotFound(new { error = new { code = 404, message = "项目不存在" } });
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Create([FromBody] CreateProjectRequest request)
    {
        try
        {
            var result = await _projects.CreateAsync(request);
            return Ok(result);
        }
        catch (BusinessException ex)
        {
            return Error(ex);
        }
    }

    [HttpPut("{id:int}")]
    [Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateProjectRequest request)
    {
        try
        {
            var result = await _projects.UpdateAsync(id, request);
            return Ok(result);
        }
        catch (BusinessException ex)
        {
            return Error(ex);
        }
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Delete(int id)
    {
        try
        {
            await _projects.DeleteAsync(id);
            return NoContent();
        }
        catch (BusinessException ex)
        {
            return Error(ex);
        }
    }

    [HttpPost("{id:int}/copy")]
    [Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Copy(int id, [FromBody] CopyProjectRequest request)
    {
        try
        {
            var result = await _projects.CopyAsync(id, request);
            return Ok(result);
        }
        catch (BusinessException ex)
        {
            return Error(ex);
        }
    }

    // ---- 成员（对齐统一契约 §6：GET/POST /api/projects/{id}/members） ----
    [HttpGet("{id:int}/members")]
    public async Task<IActionResult> ListMembers(int id)
    {
        try { return Ok(await _projects.ListMembersAsync(id)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost("{id:int}/members")]
    [Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> AddMember(int id, [FromBody] AddProjectMemberRequest request)
    {
        try { return Ok(await _projects.AddMemberAsync(id, request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("{id:int}/members/{userId:guid}")]
    [Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> UpdateMemberRoles(int id, Guid userId, [FromBody] UpdateProjectMemberRolesRequest request)
    {
        try { return Ok(await _projects.UpdateMemberRolesAsync(id, userId, request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpDelete("{id:int}/members/{userId:guid}")]
    [Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> RemoveMember(int id, Guid userId)
    {
        try { return Ok(await _projects.RemoveMemberAsync(id, userId)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    // ---- 项目状态 / 生命周期（配置） ----
    [HttpGet("statuses")]
    public async Task<IActionResult> ListProjectStatuses()
    {
        try { return Ok(await _projects.ListProjectStatusesAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("lifecycle_phases")]
    public async Task<IActionResult> ListLifecyclePhases()
    {
        try { return Ok(await _projects.ListLifecyclePhasesAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    /// <summary>项目可用模块清单（权威来源，设置页"模块"tab 渲染用）。</summary>
    [HttpGet("modules")]
    public async Task<IActionResult> ListModules()
    {
        try { return Ok(await _projects.ListModulesAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    /// <summary>可选用户列表（项目成员"添加成员"下拉，对所有登录用户开放）。</summary>
    [HttpGet("assignable_users")]
    public async Task<IActionResult> ListAssignableUsers()
    {
        try { return Ok(await _users.ListAssignableAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    // ---- 收藏（对齐 OpenProject Favorite）----

    /// <summary>收藏项目（幂等）。</summary>
    [HttpPost("{id:int}/favorite")]
    public async Task<IActionResult> AddFavorite(int id)
    {
        try
        {
            var userId = CurrentUserId();
            await _projects.ToggleFavoriteAsync(id, userId, true);
            return Ok(new { favorited = true });
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    /// <summary>取消收藏项目（幂等）。</summary>
    [HttpDelete("{id:int}/favorite")]
    public async Task<IActionResult> RemoveFavorite(int id)
    {
        try
        {
            var userId = CurrentUserId();
            await _projects.ToggleFavoriteAsync(id, userId, false);
            return Ok(new { favorited = false });
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    // ---- 归档/激活（对齐 OpenProject Archive）----

    /// <summary>归档项目。归档后默认列表不可见，需 includeArchived=true 才显示。</summary>
    [HttpPost("{id:int}/archive")]
    [Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Archive(int id)
    {
        try
        {
            await _projects.ArchiveAsync(id);
            return Ok(new { archived = true });
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    /// <summary>激活已归档项目。</summary>
    [HttpPost("{id:int}/activate")]
    [Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Activate(int id)
    {
        try
        {
            await _projects.ActivateAsync(id);
            return Ok(new { archived = false });
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    private Guid? CurrentUserIdOrNull()
    {
        var v = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(v, out var id) ? id : null;
    }

    private Guid CurrentUserId()
    {
        var v = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(v, out var id) ? id : Guid.Empty;
    }
}
