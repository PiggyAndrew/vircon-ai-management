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

        return services;
    }
}