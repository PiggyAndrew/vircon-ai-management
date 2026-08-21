using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using HkSzBim.Infrastructure.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace HkSzBim.Api.Controllers;

[ApiController]
[Route("api/orders")]
[Authorize]
public class OrdersController : ControllerBase
{
    private readonly HkSzBimDbContext _db;
    private readonly IOrderSyncService _sync;

    public OrdersController(HkSzBimDbContext db, IOrderSyncService sync)
    {
        _db = db;
        _sync = sync;
    }

    [HttpGet]
    public async Task<IActionResult> List([FromQuery] string? projectCode, CancellationToken ct)
    {
        var query = _db.OrderSyncs.AsNoTracking();
        if (!string.IsNullOrWhiteSpace(projectCode))
            query = query.Where(o => o.ProjectCode == projectCode);

        var items = await query.OrderByDescending(o => o.SyncedAt).ToListAsync(ct);

        var projectCodes = items.Select(o => o.ProjectCode).Distinct().ToList();
        var projectNames = await _db.Projects
            .Where(p => projectCodes.Contains(p.Identifier))
            .Select(p => new { p.Identifier, p.Name })
            .ToDictionaryAsync(p => p.Identifier, p => p.Name, ct);

        var dto = items.Select(o => new OrderDto
        {
            Id = o.Id,
            OrderCode = o.OrderCode,
            ProjectCode = o.ProjectCode,
            ProjectName = projectNames.TryGetValue(o.ProjectCode, out var name) ? name : string.Empty,
            PhaseName = o.PhaseName,
            Amount = o.Amount,
            PaymentStatus = o.PaymentStatus.ToString(),
            DueDate = o.DueDate,
            SyncedAt = o.SyncedAt
        }).ToList();

        return Ok(dto);
    }

    [HttpPost("sync")]
    [Authorize(Roles = Roles.CompanyAdmin)]
    public async Task<IActionResult> Sync(CancellationToken ct)
    {
        var result = await _sync.SyncAsync(ct);
        return Ok(result);
    }
}