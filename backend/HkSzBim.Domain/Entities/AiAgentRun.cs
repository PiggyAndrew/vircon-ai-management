namespace HkSzBim.Domain.Entities;

/// <summary>AI 适配层审计记录（每次 AI 调用记一笔，写操作需人工确认）。</summary>
public class AiAgentRun
{
    public int Id { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public string? Input { get; set; }
    public string? Output { get; set; }
    public bool Succeeded { get; set; }
    public string? Error { get; set; }
    /// <summary>Pending / Confirmed / Rejected。</summary>
    public string Status { get; set; } = "Pending";
    public Guid? ConfirmedBy { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}