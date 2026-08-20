using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

[Route("api/projects")]
[Authorize]
public class ProjectsController : ApiControllerBase
{
    private const string ManagerRoles = $"{Roles.CompanyAdmin},{Roles.HkManager}";

    private readonly IProjectService _projects;

    public ProjectsController(IProjectService projects) => _projects = projects;

    /// <summary>项目列表。status 按项目状态筛；teamId 筛"该团队成员有承接任务"的项目。</summary>
    [HttpGet]
    public async Task<IActionResult> List([FromQuery] ProjectStatus? status, [FromQuery] int? teamId)
    {
        var query = new ProjectListQuery { Status = status, TeamId = teamId };
        var result = await _projects.ListAsync(query);
        return Ok(result);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        var result = await _projects.GetAsync(id);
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
}
