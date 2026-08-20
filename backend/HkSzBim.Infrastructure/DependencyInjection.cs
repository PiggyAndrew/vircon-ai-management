using HkSzBim.Application.Common;
using HkSzBim.Application.Interfaces;
using HkSzBim.Application.Services;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;
using HkSzBim.Infrastructure.Jobs;
using HkSzBim.Infrastructure.Lark;
using HkSzBim.Infrastructure.Services;
using Hangfire;
using Hangfire.PostgreSql;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace HkSzBim.Infrastructure;

public static class DependencyInjection
{
    public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
    {
        var connectionString = configuration.GetConnectionString("HkSzBim");
        services.AddDbContext<HkSzBimDbContext>(options =>
            options.UseNpgsql(connectionString));

        services.AddIdentityCore<AppUser>(options =>
        {
            options.Password.RequireDigit = false;
            options.Password.RequiredLength = 6;
            options.Password.RequireNonAlphanumeric = false;
            options.Password.RequireUppercase = false;
            options.Password.RequireLowercase = false;
        })
        .AddRoles<IdentityRole<Guid>>()
        .AddEntityFrameworkStores<HkSzBimDbContext>();

        services.Configure<LarkSettings>(configuration.GetSection("Lark"));
        services.AddHttpClient("Lark");

        services.AddScoped<ILarkApiClient, LarkApiClient>();
        services.AddScoped<IOrderSyncService, OrderSyncService>();
        services.AddScoped<ITimesheetService, TimesheetService>();
        services.AddScoped<IDashboardService, DashboardService>();
        services.AddScoped<IReportsService, ReportsService>();
        services.AddScoped<IResourceMetricsService, ResourceMetricsService>();
        services.AddScoped<IDashboardNotifier, DashboardNotifier>();
        services.AddScoped<OrderSyncJob>();
        services.AddScoped<OverdueScanJob>();

        services.AddSignalR();

        AddHangfire(services, connectionString);

        return services;
    }

    private static void AddHangfire(IServiceCollection services, string? connectionString)
    {
        if (string.IsNullOrEmpty(connectionString))
            return;

        services.AddHangfire(config => config.UsePostgreSqlStorage(options =>
            options.UseNpgsqlConnection(connectionString)));
        services.AddHangfireServer();

        try
        {
            RecurringJob.AddOrUpdate<OrderSyncJob>(
                "order-sync-hourly",
                job => job.SyncOrdersAsync(),
                "0 * * * *");

            RecurringJob.AddOrUpdate<OverdueScanJob>(
                "overdue-scan",
                job => job.ExecuteAsync(CancellationToken.None),
                "*/15 * * * *");
        }
        catch (Exception)
        {
            using var provider = services.BuildServiceProvider();
            provider.GetService<ILoggerFactory>()?.CreateLogger("Hangfire")
                .LogWarning("Hangfire 后台任务注册失败（数据库未就绪），稍后可通过 API 手动触发");
        }
    }
}