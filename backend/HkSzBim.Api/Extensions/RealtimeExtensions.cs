using HkSzBim.Application.Hubs;
using Microsoft.AspNetCore.Builder;

namespace HkSzBim.Api.Extensions;

public static class RealtimeExtensions
{
    public static WebApplication MapDashboardHub(this WebApplication app)
    {
        app.MapHub<DashboardHub>("/hubs/dashboard");
        return app;
    }
}