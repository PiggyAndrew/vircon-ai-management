using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.DTOs;

// ===== 计算输入（Infrastructure 聚合后传入纯计算器） =====

public class ResourceMetricsInput
{
    public DateTime Now { get; set; }
    public IReadOnlyList<ResourceTeamInput> Teams { get; set; } = [];
    public IReadOnlyList<ResourceMemberInput> Members { get; set; } = [];
    public IReadOnlyList<ResourceTaskInput> Tasks { get; set; } = [];
}

public class ResourceTeamInput
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public TeamKind Kind { get; set; }
    public int? PairTeamId { get; set; }
}

public class ResourceMemberInput
{
    public Guid UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? TeamId { get; set; }
    public IReadOnlyList<string> Skills { get; set; } = [];
}

public class ResourceTaskInput
{
    public Guid AssignedToId { get; set; }
    public TaskState TaskStatus { get; set; }
    public DateTime SlaDeadline { get; set; }
    public decimal StdHours { get; set; }
}

// ===== 输出 =====

public class ResourceMetricsDto
{
    public DateTime GeneratedAt { get; set; }
    public IReadOnlyList<TeamResourceSummaryDto> Teams { get; set; } = [];
    public IReadOnlyList<MemberResourceMetricsDto> Members { get; set; } = [];
}

/// <summary>团队维度汇总（按成员指标求和/加权）。</summary>
public class TeamResourceSummaryDto
{
    public int TeamId { get; set; }
    public string TeamName { get; set; } = string.Empty;
    public string Kind { get; set; } = string.Empty;
    public int? PairTeamId { get; set; }
    public int MemberCount { get; set; }
    public int ActiveTaskCount { get; set; }
    public decimal AssignedHours { get; set; }
    public int TotalTaskCount { get; set; }
    public int OverdueCount { get; set; }
    public int CompletedCount { get; set; }
    public double CompletionRate { get; set; }
}

/// <summary>成员维度 7 指标（P2 中轨资源仪表盘前置，最小可用结构）。</summary>
public class MemberResourceMetricsDto
{
    public Guid UserId { get; set; }
    public string DisplayName { get; set; } = string.Empty;
    public string Role { get; set; } = string.Empty;
    public int? TeamId { get; set; }
    public string? TeamName { get; set; }
    public IReadOnlyList<string> Skills { get; set; } = [];

    /// <summary>指标1：在手任务数（未完成，含 Blocked/Review）。</summary>
    public int ActiveTaskCount { get; set; }

    /// <summary>指标2：在手标准工时合计（负荷，工时维度）。</summary>
    public decimal AssignedHours { get; set; }

    /// <summary>指标3：累计被派任务数。</summary>
    public int TotalTaskCount { get; set; }

    /// <summary>指标4：逾期任务数（SLA 已过且未完成）。</summary>
    public int OverdueCount { get; set; }

    /// <summary>指标5：已完成任务数。</summary>
    public int CompletedCount { get; set; }

    /// <summary>指标6：完成率 = 已完成/累计（0-1，无任务为 0）。</summary>
    public double CompletionRate { get; set; }

    /// <summary>指标7：技能匹配率。P1 契约 TaskItem 无技能要求字段，暂无法计算恒为 null；P2 派单技能匹配接入后填充。</summary>
    public double? SkillMatchRate { get; set; }
}
