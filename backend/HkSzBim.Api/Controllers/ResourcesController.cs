using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

/// <summary>资源仪表盘（P2 前置，P1 提供最小可用 7 指标）。</summary>
[ApiController]
[Route("api/resources")]
[Authorize(Roles = Roles.CompanyAdmin + "," + Roles.HkManager)]
public class ResourcesController : ControllerBase
{
    private readonly IResourceMetricsService _service;

    public ResourcesController(IResourceMetricsService service)
    {
        _service = service;
    }

    [HttpGet("metrics")]
    public async Task<IActionResult> Metrics([FromQuery] int? teamId, CancellationToken ct)
    {
        var data = await _service.GetMetricsAsync(teamId, ct);
        return Ok(data);
    }
}
