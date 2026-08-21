using HkSzBim.Application.Interfaces;
using HkSzBim.Application.Services;
using HkSzBim.Infrastructure.Repositories;
using HkSzBim.Infrastructure.Services;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.Server.Kestrel.Core;

namespace HkSzBim.Api.Extensions;

public static class BusinessServicesExtensions
{
    public const long MaxUploadBytes = 200 * 1024 * 1024;

    public static IServiceCollection AddBusinessServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.Configure<FormOptions>(o => o.MultipartBodyLengthLimit = MaxUploadBytes);
        services.Configure<KestrelServerOptions>(o => o.Limits.MaxRequestBodySize = MaxUploadBytes);

        services.Configure<MinioOptions>(configuration.GetSection("MinIO"));
        services.AddSingleton<IStorageService, MinioStorage>();

        services.AddScoped<IProjectRepository, ProjectRepository>();
        services.AddScoped<IDocumentRepository, DocumentRepository>();
        services.AddScoped<ITaskRepository, TaskRepository>();

        services.AddScoped<IReadinessService, ReadinessService>();
        services.AddScoped<IGateService, GateService>();
        services.AddScoped<IDocumentService, DocumentService>();
        services.AddScoped<IAssigneeValidator, AssigneeValidator>();
        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<IProjectService, ProjectService>();

        // ---- WorkPackage 体系（对齐 OpenProject，技术路线V2 §4） ----
        services.AddScoped<IWorkPackageRepository, WorkPackageRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IAiRunRepository, AiRunRepository>();

        services.AddScoped<IWorkPackageService, WorkPackageService>();
        services.AddScoped<IWorkPackageSettingsService, WorkPackageSettingsService>();
        services.AddScoped<ITimeEntryService, TimeEntryService>();
        services.AddScoped<IWikiService, WikiService>();
        services.AddScoped<IRoleService, RoleService>();
        services.AddScoped<IUserAdminService, UserAdminService>();
        services.AddScoped<IAiAgentService, AiAgentService>();

        return services;
    }
}