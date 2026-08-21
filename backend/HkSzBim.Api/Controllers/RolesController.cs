using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

/// <summary>双层权限（项目角色 + 全局角色 + 用户-全局角色绑定 + 权限点清单），对齐 OpenProject。</summary>
[Route("api")]
[Authorize]
public class RolesController : ApiControllerBase
{
    private readonly IRoleService _roles;

    public RolesController(IRoleService roles) => _roles = roles;

    // ---- 项目角色 ----
    [HttpGet("roles")]
    public async Task<IActionResult> ListRoles()
    {
        try { return Ok(await _roles.ListRolesAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost("roles")]
    public async Task<IActionResult> CreateRole([FromBody] SaveRoleRequest request)
    {
        try { return Ok(await _roles.CreateRoleAsync(request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("roles/{id:int}")]
    public async Task<IActionResult> UpdateRole(int id, [FromBody] SaveRoleRequest request)
    {
        try { return Ok(await _roles.UpdateRoleAsync(id, request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpDelete("roles/{id:int}")]
    public async Task<IActionResult> DeleteRole(int id)
    {
        try
        {
            await _roles.DeleteRoleAsync(id);
            return NoContent();
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    // ---- 全局角色 ----
    [HttpGet("global_roles")]
    public async Task<IActionResult> ListGlobalRoles()
    {
        try { return Ok(await _roles.ListGlobalRolesAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost("global_roles")]
    public async Task<IActionResult> CreateGlobalRole([FromBody] SaveGlobalRoleRequest request)
    {
        try { return Ok(await _roles.CreateGlobalRoleAsync(request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("global_roles/{id:int}")]
    public async Task<IActionResult> UpdateGlobalRole(int id, [FromBody] SaveGlobalRoleRequest request)
    {
        try { return Ok(await _roles.UpdateGlobalRoleAsync(id, request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpDelete("global_roles/{id:int}")]
    public async Task<IActionResult> DeleteGlobalRole(int id)
    {
        try
        {
            await _roles.DeleteGlobalRoleAsync(id);
            return NoContent();
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    // ---- 用户 → 全局角色绑定 ----
    [HttpGet("user_global_roles")]
    public async Task<IActionResult> ListUserGlobalRoles()
    {
        try { return Ok(await _roles.ListUserGlobalRolesAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("user_global_roles/{userId:guid}")]
    public async Task<IActionResult> GetUserGlobalRoles(Guid userId)
    {
        try { return Ok(await _roles.GetUserGlobalRolesAsync(userId)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("user_global_roles/{userId:guid}")]
    public async Task<IActionResult> SetUserGlobalRoles(Guid userId, [FromBody] SetUserGlobalRolesRequest request)
    {
        try { return Ok(await _roles.SetUserGlobalRolesAsync(userId, request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    // ---- 权限点清单 ----
    [HttpGet("permission_defs/project")]
    public async Task<IActionResult> ProjectPermissionDefs()
    {
        try { return Ok(await _roles.ListProjectPermissionDefsAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("permission_defs/global")]
    public async Task<IActionResult> GlobalPermissionDefs()
    {
        try { return Ok(await _roles.ListGlobalPermissionDefsAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }
}