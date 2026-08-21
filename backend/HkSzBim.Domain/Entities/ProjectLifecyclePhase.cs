namespace HkSzBim.Domain.Entities;

/// <summary>项目生命周期阶段（启动/规划/执行/收尾，可选）。</summary>
public class ProjectLifecyclePhase
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
}