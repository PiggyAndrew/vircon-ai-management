using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;

namespace HkSzBim.Application.Services;

public class ReadinessService : IReadinessService
{
    private readonly IProjectRepository _projects;
    private readonly IDocumentRepository _documents;

    public ReadinessService(IProjectRepository projects, IDocumentRepository documents)
    {
        _projects = projects;
        _documents = documents;
    }

    public async Task<ProjectReadinessDto> GetReadinessAsync(int projectId, CancellationToken ct = default)
    {
        var project = await _projects.GetByIdAsync(projectId, ct);
        if (project is null)
            throw new BusinessException(404, "项目不存在");

        var docs = await _documents.GetByProjectAsync(projectId, ct);
        return ReadinessCalculator.Calculate(projectId, docs.Select(d => d.DocType));
    }
}