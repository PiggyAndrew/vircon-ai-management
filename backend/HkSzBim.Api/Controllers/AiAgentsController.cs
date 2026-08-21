using System.Security.Claims;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

/// <summary>AI 适配层（Agent 清单 / 运行 / 审计确认）。</summary>
[Route("api/ai")]
[Authorize]
public class AiAgentsController : ApiControllerBase
{
    private readonly IAiAgentService _ai;

    public AiAgentsController(IAiAgentService ai) => _ai = ai;

    [HttpGet("agents")]
    public async Task<IActionResult> ListAgents()
    {
        try { return Ok(await _ai.ListAgentsAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPost("agents/{agentName}/run")]
    public async Task<IActionResult> Run(string agentName, [FromBody] RunAiAgentRequest request)
    {
        try { return Ok(await _ai.RunAsync(agentName, request)); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpGet("runs")]
    public async Task<IActionResult> ListRuns()
    {
        try { return Ok(await _ai.ListRunsAsync()); }
        catch (BusinessException ex) { return Error(ex); }
    }

    [HttpPut("runs/{id:int}/confirm")]
    public async Task<IActionResult> Confirm(int id, [FromBody] ConfirmAiRunRequest request)
    {
        try { return Ok(await _ai.ConfirmAsync(id, request.Decision, CurrentUserId())); }
        catch (BusinessException ex) { return Error(ex); }
    }

    private Guid CurrentUserId()
    {
        var v = User.FindFirstValue(ClaimTypes.NameIdentifier);
        return Guid.TryParse(v, out var id) ? id : Guid.Empty;
    }
}