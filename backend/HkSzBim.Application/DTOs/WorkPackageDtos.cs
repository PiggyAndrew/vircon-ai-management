namespace HkSzBim.Application.DTOs;

// ---------- 工作包 ----------

public class WorkPackageListQuery
{
    public int? ProjectId { get; set; }
    public int? TypeId { get; set; }
    public int? StatusId { get; set; }
    public Guid? AssigneeId { get; set; }
    public int? ParentId { get; set; }
    public int? VersionId { get; set; }
    public string? Search { get; set; }
}

public class CreateWorkPackageRequest
{
    public int ProjectId { get; set; }
    public int TypeId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int? ParentId { get; set; }
    public int? StatusId { get; set; }
    public int? PriorityId { get; set; }
    public Guid? AssigneeId { get; set; }
    public Guid? ResponsibleId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public int? DurationDays { get; set; }
    public decimal? EstimatedHours { get; set; }
    public int? VersionId { get; set; }
    public int? CategoryId { get; set; }
}

public class UpdateWorkPackageRequest
{
    public string? Subject { get; set; }
    public string? Description { get; set; }
    public int? ParentId { get; set; }
    public int? TypeId { get; set; }
    public int? PriorityId { get; set; }
    public Guid? AssigneeId { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public int? DurationDays { get; set; }
    public decimal? EstimatedHours { get; set; }
    public int? PercentDone { get; set; }
    public int? VersionId { get; set; }
    public int? CategoryId { get; set; }
}

public class UpdateWorkPackageStatusRequest
{
    public int StatusId { get; set; }
}

public class AssignWorkPackageRequest
{
    public Guid? AssigneeId { get; set; }
}

public class SetWorkPackageResponsibleRequest
{
    public Guid? ResponsibleId { get; set; }
}

public class CustomValueDto
{
    public int CustomFieldId { get; set; }
    public string? Value { get; set; }
}

public class UpdateCustomValuesRequest
{
    public List<CustomValueDto> Values { get; set; } = new();
}

public class WorkPackageDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int? ParentId { get; set; }
    public int TypeId { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public string Subject { get; set; } = string.Empty;
    public string? Description { get; set; }
    public int StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public int PriorityId { get; set; }
    public string PriorityName { get; set; } = string.Empty;
    public Guid? AssigneeId { get; set; }
    public string? AssigneeName { get; set; }
    public Guid? ResponsibleId { get; set; }
    public string? ResponsibleName { get; set; }
    public Guid AuthorId { get; set; }
    public string? AuthorName { get; set; }
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public int? DurationDays { get; set; }
    public decimal? EstimatedHours { get; set; }
    public decimal? LoggedHours { get; set; }
    public int PercentDone { get; set; }
    public int? VersionId { get; set; }
    public string? VersionName { get; set; }
    public int? CategoryId { get; set; }
    public string? CategoryName { get; set; }
    public List<CustomValueDto> CustomValues { get; set; } = new();
    public List<Guid> Watchers { get; set; } = new();
    public DateTime CreatedAt { get; set; }
    public DateTime UpdatedAt { get; set; }
}

// ---------- 工作包关系 ----------

public class CreateWorkPackageRelationRequest
{
    public int ToId { get; set; }
    public string RelationType { get; set; } = "precedes";
}

public class WorkPackageRelationDto
{
    public int Id { get; set; }
    public int FromId { get; set; }
    public int ToId { get; set; }
    public string RelationType { get; set; } = "precedes";
}

// ---------- 评论 / 活动 ----------

public class CreateJournalRequest
{
    public string Action { get; set; } = "comment";
    public string? Details { get; set; }
    public string? Note { get; set; }
}

public class JournalDto
{
    public int Id { get; set; }
    public int WorkPackageId { get; set; }
    public Guid? UserId { get; set; }
    public string? UserDisplayName { get; set; }
    public string Action { get; set; } = string.Empty;
    public string? Details { get; set; }
    public string? Note { get; set; }
    public DateTime CreatedAt { get; set; }
}

// ---------- 甘特 / 看板 ----------

public class WorkPackageBoardColumn
{
    public int StatusId { get; set; }
    public string StatusName { get; set; } = string.Empty;
    public string Color { get; set; } = "#909399";
    public List<WorkPackageDto> Items { get; set; } = new();
}

public class WorkPackageBoardDto
{
    public List<WorkPackageBoardColumn> Columns { get; set; } = new();
}

public class GanttItemDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int? ParentId { get; set; }
    public string Subject { get; set; } = string.Empty;
    public int TypeId { get; set; }
    public string TypeName { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public int? DurationDays { get; set; }
    public decimal? EstimatedHours { get; set; }
    public decimal? LoggedHours { get; set; }
    public int PercentDone { get; set; }
    public List<WorkPackageRelationDto> Relations { get; set; } = new();
}