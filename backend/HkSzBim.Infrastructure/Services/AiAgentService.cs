using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Entities;
using HkSzBim.Infrastructure.Data;

namespace HkSzBim.Infrastructure.Services;

/// <summary>
/// AI 适配层服务：统一入口 + 审计（AiAgentRun）。
/// Agent 为骨架实现（记录一次调用，写操作待人工确认），后续接入真实 LLMProvider。
/// </summary>
public class AiAgentService : IAiAgentService
{
    private readonly IAiRunRepository _runs;

    public AiAgentService(IAiRunRepository runs) => _runs = runs;

    private static readonly AiAgentDefDto[] KnownAgents =
    {
        new() { Name = "assign-dispatcher", DisplayName = "AI 协助派单", Description = "按技能与负荷建议负责人" },
        new() { Name = "contract-parser", DisplayName = "AI 读合同建任务", Description = "解析合同生成工作包树与时间节点" },
        new() { Name = "summary", DisplayName = "AI 摘要", Description = "生成工作包摘要" }
    };

    public Task<IReadOnlyList<AiAgentDefDto>> ListAgentsAsync(CancellationToken ct = default) =>
        Task.FromResult<IReadOnlyList<AiAgentDefDto>>(KnownAgents.ToList());

    public async Task<AiAgentRunDto> RunAsync(string agentName, RunAiAgentRequest request, CancellationToken ct = default)
    {
        if (KnownAgents.All(a => a.Name != agentName))
            throw new BusinessException(404, $"未知 Agent：{agentName}");

        var run = new AiAgentRun
        {
            AgentName = agentName,
            Input = request.Input,
            Output = $"[{agentName}] 建议已生成，等待人工确认", // 骨架实现：AI 只做建议，写操作由人决策
            Succeeded = true,
            Status = AiRunStatus.Pending,
            CreatedAt = DateTime.UtcNow
        };
        await _runs.AddAsync(run, ct);
        return ToDto(run);
    }

    public async Task<IReadOnlyList<AiAgentRunDto>> ListRunsAsync(CancellationToken ct = default)
    {
        var runs = await _runs.ListRunsAsync(ct);
        return runs.Select(ToDto).ToList();
    }

    public async Task<AiAgentRunDto> ConfirmAsync(int id, string decision, Guid confirmedBy, CancellationToken ct = default)
    {
        if (decision != AiRunStatus.Confirmed && decision != AiRunStatus.Rejected)
            throw new BusinessException(400, "decision 必须是 Confirmed 或 Rejected");

        var run = await _runs.GetAsync(id, ct);
        if (run is null)
            throw new BusinessException(404, "AI 运行记录不存在");
        if (run.Status != AiRunStatus.Pending)
            throw new BusinessException(409, "该运行记录已确认，不能重复操作");

        run.Status = decision;
        run.ConfirmedBy = confirmedBy;
        await _runs.UpdateAsync(run, ct);
        return ToDto(run);
    }

    private static AiAgentRunDto ToDto(AiAgentRun run) => new()
    {
        Id = run.Id,
        AgentName = run.AgentName,
        Input = run.Input,
        Output = run.Output,
        Succeeded = run.Succeeded,
        Error = run.Error,
        Status = run.Status,
        ConfirmedBy = run.ConfirmedBy,
        CreatedAt = run.CreatedAt
    };
}