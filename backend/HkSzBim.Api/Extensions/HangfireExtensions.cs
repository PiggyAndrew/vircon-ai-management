using Hangfire;
using Hangfire.Dashboard;
using HkSzBim.Domain.Constants;
using Microsoft.AspNetCore.Builder;

namespace HkSzBim.Api.Extensions;

public static class HangfireExtensions
{
    public static WebApplication UseHangfireDashboardWithAuth(this WebApplication app)
    {
        app.UseHangfireDashboard("/hangfire", new DashboardOptions
        {
            Authorization = new[] { new HangfireCompanyAdminFilter() },
            DashboardTitle = "港深 BIM · 后台任务",
            StatsPollingInterval = 5000
        });
        return app;
    }
}

public class HangfireCompanyAdminFilter : IDashboardAuthorizationFilter
{
    public bool Authorize(DashboardContext context)
    {
        var httpContext = context.GetHttpContext();
        return httpContext.User?.IsInRole(Roles.CompanyAdmin) == true;
    }
}