using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

/// <summary>用户管理（仅公司管理员，对齐 OpenProject 用户管理）。</summary>
[Route("api/admin/users")]
[Authorize(Roles = Roles.CompanyAdmin)]
public class UsersAdminController : ApiControllerBase
{
    private readonly IUserAdminService _users;

    public UsersAdminController(IUserAdminService users) => _users = users;

    [HttpGet]
    public async Task<IActionResult> List()
    {
        try { return Ok(await _users.ListAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateUserRequest request)
    {
        try { return Ok(await _users.CreateAsync(request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("{id:guid}")]
    public async Task<IActionResult> Update(Guid id, [FromBody] UpdateUserRequest request)
    {
        try { return Ok(await _users.UpdateAsync(id, request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> Delete(Guid id)
    {
        try
        {
            await _users.DeleteAsync(id);
            return NoContent();
        }
        catch (BusinessException ex) { return Error(ex); }
    }
}