using HkSzBim.Application.DTOs;
using HkSzBim.Application.Hubs;
using HkSzBim.Application.Interfaces;
using Microsoft.AspNetCore.SignalR;

namespace HkSzBim.Application.Services;

public class DashboardNotifier : IDashboardNotifier
{
    private readonly IHubContext<DashboardHub> _hub;

    public DashboardNotifier(IHubContext<DashboardHub> hub)
    {
        _hub = hub;
    }

    public async Task NotifyDashboardUpdatedAsync(DashboardUpdatePayload payload)
    {
        await _hub.Clients.All.SendAsync("dashboard.updated", payload);
    }
}