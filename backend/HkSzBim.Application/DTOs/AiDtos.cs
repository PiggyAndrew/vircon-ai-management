namespace HkSzBim.Application.DTOs;

// ---------- AI 适配层（审计） ----------

public class AiAgentDefDto
{
    public string Name { get; set; } = string.Empty;
    public string DisplayName { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
}

public class RunAiAgentRequest
{
    public string? Input { get; set; }
}

public class AiAgentRunDto
{
    public int Id { get; set; }
    public string AgentName { get; set; } = string.Empty;
    public string? Input { get; set; }
    public string? Output { get; set; }
    public bool Succeeded { get; set; }
    public string? Error { get; set; }
    public string Status { get; set; } = "Pending";
    public Guid? ConfirmedBy { get; set; }
    public DateTime CreatedAt { get; set; }
}

public class ConfirmAiRunRequest
{
    public string Decision { get; set; } = "Confirmed";
}