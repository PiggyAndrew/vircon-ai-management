using HkSzBim.Application.DTOs;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Entities;

namespace HkSzBim.Application.Interfaces;

/// <summary>工作包服务（CRUD / 状态流转 / 指派 / 工时聚合 / 评论 / 关系 / 关注 / 看板 / 甘特）。</summary>
public interface IWorkPackageService
{
    Task<IReadOnlyList<WorkPackageDto>> ListAsync(WorkPackageListQuery query, CancellationToken ct = default);
    Task<WorkPackageDto?> GetAsync(int id, CancellationToken ct = default);
    Task<WorkPackageDto> CreateAsync(CreateWorkPackageRequest request, Guid createdBy, CancellationToken ct = default);
    Task<WorkPackageDto> UpdateAsync(int id, UpdateWorkPackageRequest request, Guid updatedBy, CancellationToken ct = default);
    Task DeleteAsync(int id, Guid deletedBy, CancellationToken ct = default);
    Task<WorkPackageDto> ChangeStatusAsync(int id, int statusId, Guid userId, CancellationToken ct = default);
    Task<WorkPackageDto> AssignAsync(int id, Guid? assigneeId, Guid userId, CancellationToken ct = default);
    Task<WorkPackageDto> SetResponsibleAsync(int id, Guid? responsibleId, Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<int>> GetAllowedNextStatusesAsync(int id, CancellationToken ct = default);
    Task<WorkPackageDto> UpdateCustomValuesAsync(int id, UpdateCustomValuesRequest request, Guid userId, CancellationToken ct = default);
    Task<IReadOnlyList<Guid>> ToggleWatcherAsync(int id, Guid userId, CancellationToken ct = default);

    // 关系
    Task<IReadOnlyList<WorkPackageRelationDto>> ListRelationsAsync(int id, CancellationToken ct = default);
    Task<WorkPackageRelationDto> AddRelationAsync(int id, CreateWorkPackageRelationRequest request, CancellationToken ct = default);
    Task DeleteRelationAsync(int id, int relationId, CancellationToken ct = default);

    // 评论 / 活动
    Task<IReadOnlyList<JournalDto>> ListJournalsAsync(int id, CancellationToken ct = default);
    Task<JournalDto> AddCommentAsync(int id, string note, Guid userId, CancellationToken ct = default);

    // 视图
    Task<WorkPackageBoardDto> GetBoardAsync(int? projectId, CancellationToken ct = default);
    Task<IReadOnlyList<GanttItemDto>> GetGanttAsync(int? projectId, CancellationToken ct = default);
}

/// <summary>工作包服务 + 配置（类型/状态/优先级/版本/类别/工作流/自定义字段）的管理接口。</summary>
public interface IWorkPackageSettingsService
{
    Task<IReadOnlyList<WorkPackageTypeDto>> ListTypesAsync(CancellationToken ct = default);
    Task<WorkPackageTypeDto> AddTypeAsync(WorkPackageTypeDto request, CancellationToken ct = default);
    Task<IReadOnlyList<WpStatusDto>> ListStatusesAsync(CancellationToken ct = default);
    Task<WpStatusDto> AddStatusAsync(WpStatusDto request, CancellationToken ct = default);
    Task<WpStatusDto> UpdateStatusAsync(int id, WpStatusDto request, CancellationToken ct = default);
    Task<IReadOnlyList<WpPriorityDto>> ListPrioritiesAsync(CancellationToken ct = default);
    Task<IReadOnlyList<WpVersionDto>> ListVersionsAsync(int? projectId, CancellationToken ct = default);
    Task<WpVersionDto> AddVersionAsync(CreateWpVersionRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<WpCategoryDto>> ListCategoriesAsync(int? projectId, CancellationToken ct = default);
    Task<WpCategoryDto> AddCategoryAsync(CreateWpCategoryRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<WorkflowTransitionDto>> ListWorkflowsAsync(CancellationToken ct = default);
    Task<IReadOnlyList<WorkflowTransitionDto>> UpdateWorkflowsAsync(UpdateWorkflowRequest request, CancellationToken ct = default);
    Task<IReadOnlyList<CustomFieldDto>> ListCustomFieldsAsync(CancellationToken ct = default);
    Task<CustomFieldDto> AddCustomFieldAsync(CreateCustomFieldRequest request, CancellationToken ct = default);
}

public interface ITimeEntryService
{
    Task<IReadOnlyList<TimeEntryDto>> QueryAsync(TimeEntryListQuery query, CancellationToken ct = default);
    Task<IReadOnlyList<SpentTimeRowDto>> SpentTimeAsync(TimeEntryListQuery query, CancellationToken ct = default);
    Task<TimeEntryDto> CreateAsync(CreateTimeEntryRequest request, Guid userId, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}

public interface IWikiService
{
    Task<IReadOnlyList<WikiPageDto>> ListAsync(int projectId, CancellationToken ct = default);
    Task<WikiPageDto?> GetAsync(int id, CancellationToken ct = default);
    Task<WikiPageDto> SaveAsync(int projectId, SaveWikiPageRequest request, int? id, Guid? authorId, CancellationToken ct = default);
}

public interface IWorkPackageRepository
{
    Task<IReadOnlyList<WorkPackage>> QueryAsync(WorkPackageListQuery query, CancellationToken ct = default);
    Task<WorkPackage?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<IReadOnlyList<WorkPackage>> GetByProjectAsync(int projectId, CancellationToken ct = default);
    Task AddAsync(WorkPackage wp, CancellationToken ct = default);
    Task AddRangeAsync(IEnumerable<WorkPackage> wps, CancellationToken ct = default);
    Task UpdateAsync(WorkPackage wp, CancellationToken ct = default);
    Task DeleteAsync(WorkPackage wp, CancellationToken ct = default);
}