using HkSzBim.Application.DTOs;

namespace HkSzBim.Application.Interfaces;

public interface IProjectService
{
    Task<IReadOnlyList<ProjectDto>> ListAsync(ProjectListQuery query, CancellationToken ct = default);
    Task<ProjectDto?> GetAsync(int id, CancellationToken ct = default);
    Task<ProjectDto> CreateAsync(CreateProjectRequest request, CancellationToken ct = default);
    Task<ProjectDto> UpdateAsync(int id, UpdateProjectRequest request, CancellationToken ct = default);
}
