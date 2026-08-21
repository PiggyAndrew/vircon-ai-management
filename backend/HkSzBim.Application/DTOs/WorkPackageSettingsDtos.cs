namespace HkSzBim.Application.DTOs;

// ---------- 类型 / 状态 / 优先级 / 版本 / 类别 ----------

public class WorkPackageTypeDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Kind { get; set; } = "task";
    public bool IsMilestone { get; set; }
    public bool IsDefault { get; set; }
}

public class WpStatusDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public bool IsClosed { get; set; }
    public bool IsDefault { get; set; }
    public string Color { get; set; } = "#909399";
}

public class WpPriorityDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int Position { get; set; }
}

public class WpVersionDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Description { get; set; }
}

public class CreateWpVersionRequest
{
    public int ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
    public DateTime? StartDate { get; set; }
    public DateTime? DueDate { get; set; }
    public string? Description { get; set; }
}

public class WpCategoryDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
}

public class CreateWpCategoryRequest
{
    public int ProjectId { get; set; }
    public string Name { get; set; } = string.Empty;
}

// ---------- 工作流 ----------

public class WorkflowTransitionDto
{
    public int Id { get; set; }
    public int FromStatusId { get; set; }
    public int ToStatusId { get; set; }
    public string? RoleName { get; set; }
}

public class UpdateWorkflowRequest
{
    public List<WorkflowTransitionDto> Transitions { get; set; } = new();
}

// ---------- 自定义字段 ----------

public class CustomFieldDto
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string FieldType { get; set; } = "text";
    public List<string>? PossibleValues { get; set; }
}

public class CreateCustomFieldRequest
{
    public string Name { get; set; } = string.Empty;
    public string FieldType { get; set; } = "text";
    public List<string>? PossibleValues { get; set; }
}