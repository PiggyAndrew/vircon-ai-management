using System.Security.Claims;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

/// <summary>Wiki（对齐统一契约 §6：GET/POST/PUT /api/wiki_pages?projectId=）。</summary>
[Route("api/wiki_pages")]
[Authorize]
public class WikiController : ApiControllerBase
{
    private readonly IWikiService _wiki;
    private readonly IProjectService _projects;

    public WikiController(IWikiService wiki, IProjectService projects) { _wiki = wiki; _projects = projects; }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] int projectId)
    {
        var gate = await RequireModuleAsync(_projects, projectId, ProjectModules.Wiki);
        if (gate is not null) return gate;
        try { return Ok(await _wiki.ListAsync(projectId)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> Get(int id)
    {
        try
        {
            var result = await _wiki.GetAsync(id);
            if (result is null) return NotFound(new { error = new { code = 404, message = "Wiki 页面不存在" } });
            return Ok(result);
        }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromQuery] int projectId, [FromBody] SaveWikiPageRequest request)
    {
        var gate = await RequireModuleAsync(_projects, projectId, ProjectModules.Wiki);
        if (gate is not null) return gate;
        try { return Ok(await _wiki.SaveAsync(projectId, request, null, CurrentUserId())); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, [FromBody] SaveWikiPageRequest request)
    {
        try { return Ok(await _wiki.SaveAsync(id, request, id, CurrentUserId())); }
        catch (BusinessException ex) { return Error(ex); }
    }

    private Guid? CurrentUserId()
    {
        var v = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(v, out var id) ? id : null;
    }
}