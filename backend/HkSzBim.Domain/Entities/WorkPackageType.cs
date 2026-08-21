namespace HkSzBim.Domain.Entities;

/// <summary>工作包类型：任务/阶段/里程碑/缺陷/功能/用户故事（对齐 OpenProject Type）。</summary>
public class WorkPackageType
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    /// <summary>task / phase / milestone / bug / feature / story（小写，对齐前端 WorkPackageTypeKind）。</summary>
    public string Kind { get; set; } = "task";
    public bool IsMilestone { get; set; }
    public bool IsDefault { get; set; }
}