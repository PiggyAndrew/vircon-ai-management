using HkSzBim.Application.DTOs;
using HkSzBim.Domain.Entities;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.Interfaces;

public interface IDocumentService
{
    Task<DocumentDto> UploadAsync(DocumentUploadCommand command, CancellationToken ct = default);
    Task<IReadOnlyList<DocumentDto>> ListAsync(int projectId, CancellationToken ct = default);
}

public interface IStorageService
{
    Task<string> UploadAsync(string objectKey, Stream content, string contentType, long size, CancellationToken ct = default);
    Task<string> GetUrlAsync(string objectKey, CancellationToken ct = default);
    Task DeleteAsync(string objectKey, CancellationToken ct = default);
}

public interface IProjectRepository
{
    Task<Project?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Project?> GetByCodeAsync(string code, CancellationToken ct = default);
    Task<IReadOnlyList<Project>> QueryAsync(ProjectListQuery query, CancellationToken ct = default);
    Task<IReadOnlyDictionary<int, ProjectTaskCounts>> GetTaskCountsAsync(IReadOnlyCollection<int> projectIds, CancellationToken ct = default);
    Task AddAsync(Project project, CancellationToken ct = default);
    Task UpdateAsync(Project project, CancellationToken ct = default);
}

public interface IDocumentRepository
{
    Task<IReadOnlyList<Document>> GetByProjectAsync(int projectId, CancellationToken ct = default);
    Task AddAsync(Document document, CancellationToken ct = default);
}

public interface IReadinessService
{
    Task<ProjectReadinessDto> GetReadinessAsync(int projectId, CancellationToken ct = default);
}

public interface IGateService
{
    Task<bool> CanDispatchAsync(int projectId, CancellationToken ct = default);
    Task<int> GetReadinessAsync(int projectId, CancellationToken ct = default);
}