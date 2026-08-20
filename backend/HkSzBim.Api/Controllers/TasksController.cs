using System.Security.Claims;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

[Route("api/tasks")]
[Authorize]
public class TasksController : ApiControllerBase
{
    private const string ManagerRoles = $"{Roles.CompanyAdmin},{Roles.HkManager}";

    private readonly ITaskService _tasks;

    public TasksController(ITaskService tasks) => _tasks = tasks;

    [HttpGet]
    public async Task<IActionResult> List(
        [FromQuery] int? projectId,
        [FromQuery] Guid? assigneeId,
        [FromQuery] TaskState? status)
    {
        var query = new TaskListQuery { ProjectId = projectId, AssigneeId = assigneeId, Status = status };
        var result = await _tasks.ListAsync(query);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _tasks.GetAsync(id);
        if (result is null)
            return NotFound(new { error = new { code = 404, message = "任务不存在" } });
        return Ok(result);
    }

    [HttpPost]
    [Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Create([FromBody] CreateTaskRequest request)
    {
        try
        {
            var result = await _tasks.CreateAsync(request, CurrentUserId());
            return Ok(result);
        }
        catch (BusinessException ex)
        {
            return Error(ex);
        }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] UpdateTaskRequest request)
    {
        try
        {
            var result = await _tasks.UpdateAsync(id, request);
            return Ok(result);
        }
        catch (BusinessException ex)
        {
            return Error(ex);
        }
    }

    [HttpPost("{id:int}/assign")]
    [Authorize(Roles = ManagerRoles)]
    public async Task<IActionResult> Assign(int id, [FromBody] AssignTaskRequest request)
    {
        try
        {
            var result = await _tasks.AssignAsync(id, request.AssigneeId);
            return Ok(result);
        }
        catch (BusinessException ex)
        {
            return Error(ex);
        }
    }

    [HttpPost("{id:int}/status")]
    public async Task<IActionResult> ChangeStatus(int id, [FromBody] UpdateTaskStatusRequest request)
    {
        try
        {
            var result = await _tasks.ChangeStatusAsync(id, request.Status);
            return Ok(result);
        }
        catch (BusinessException ex)
        {
            return Error(ex);
        }
    }

    private Guid CurrentUserId() =>
        Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : Guid.Empty;
}