using Microsoft.AspNetCore.SignalR;

namespace HkSzBim.Application.Hubs;

public class DashboardHub : Hub
{
    public override Task OnConnectedAsync()
    {
        return base.OnConnectedAsync();
    }
}