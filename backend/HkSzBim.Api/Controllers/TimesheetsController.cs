using System.Security.Claims;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Options;

namespace HkSzBim.Api.Controllers;

[ApiController]
[Route("api/timesheets")]
public class TimesheetsController : ControllerBase
{
    private readonly ITimesheetService _service;
    private readonly IOptions<LarkSettings> _lark;

    public TimesheetsController(ITimesheetService service, IOptions<LarkSettings> lark)
    {
        _service = service;
        _lark = lark;
    }

    [HttpGet]
    [Authorize]
    public async Task<IActionResult> List(
        [FromQuery] int? projectId, [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        var userId = Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : (Guid?)null;
        var role = User.FindFirstValue(ClaimTypes.Role) ?? string.Empty;

        Guid? filterUserId = null;
        if (role == Roles.SzMember && userId.HasValue)
            filterUserId = userId;

        var items = await _service.QueryAsync(filterUserId, projectId, from, to, ct);
        return Ok(items);
    }

    [HttpPost]
    [Authorize]
    public async Task<IActionResult> Create([FromBody] CreateTimesheetRequest request, CancellationToken ct)
    {
        var userId = Guid.TryParse(User.FindFirstValue(ClaimTypes.NameIdentifier), out var id) ? id : (Guid?)null;
        if (userId is null)
            return Unauthorized(new { error = new { code = 401, message = "未登录或 Token 无效" } });

        try
        {
            var item = await _service.CreateAsync(userId.Value, request, ct);
            return Ok(item);
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(new { error = new { code = 400, message = ex.Message } });
        }
    }

    [HttpGet("open/lark")]
    public async Task<IActionResult> OpenLark(
        [FromQuery] DateTime? from, [FromQuery] DateTime? to, CancellationToken ct)
    {
        var token = Request.Headers["X-Lark-Token"].ToString();
        if (string.IsNullOrEmpty(token) || !string.Equals(token, _lark.Value.ReadToken, StringComparison.Ordinal))
            return Unauthorized(new { error = new { code = 401, message = "飞书只读令牌无效" } });

        var items = await _service.QueryAsync(null, null, from, to, ct);
        return Ok(items);
    }
}