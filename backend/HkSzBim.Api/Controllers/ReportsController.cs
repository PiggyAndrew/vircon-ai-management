using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace HkSzBim.Api.Controllers;

[ApiController]
[Route("api/reports")]
[Authorize(Roles = Roles.CompanyAdmin + "," + Roles.HkManager)]
public class ReportsController : ControllerBase
{
    private readonly IReportsService _service;

    public ReportsController(IReportsService service)
    {
        _service = service;
    }

    [HttpGet("monthly")]
    public async Task<IActionResult> Monthly([FromQuery] int? year, [FromQuery] int? month, CancellationToken ct)
    {
        var now = DateTime.UtcNow;
        var y = year ?? now.Year;
        var m = month ?? now.Month;

        if (y < 2000 || y > 2100 || m < 1 || m > 12)
            return BadRequest(new { error = new { code = 400, message = "year/month 参数无效" } });

        var data = await _service.GetMonthlyAsync(y, m, ct);
        return Ok(data);
    }
}