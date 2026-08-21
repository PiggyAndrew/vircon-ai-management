namespace HkSzBim.Domain.Entities;

/// <summary>可配置工作流：谁在状态 A 可流转到状态 B（可选限定角色）。</summary>
public class WorkflowTransition
{
    public int Id { get; set; }
    public int FromStatusId { get; set; }
    public int ToStatusId { get; set; }
    public string? RoleName { get; set; }
}