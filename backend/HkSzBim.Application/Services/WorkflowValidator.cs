using HkSzBim.Domain.Entities;

namespace HkSzBim.Application.Services;

/// <summary>
/// 可配置工作流校验：根据 WorkflowTransition 判断状态流转（替代旧硬编码 TaskStateMachine）。
/// </summary>
public static class WorkflowValidator
{
    /// <summary>从 fromStatusId 允许流转到的状态 id 集合（可按角色限定，RoleName 为空表示任意角色）。</summary>
    public static IReadOnlyList<int> AllowedNextStatuses(
        IEnumerable<WorkflowTransition> transitions, int fromStatusId, string? roleName = null)
    {
        return transitions
            .Where(t => t.FromStatusId == fromStatusId
                && (string.IsNullOrEmpty(t.RoleName) || t.RoleName == roleName))
            .Select(t => t.ToStatusId)
            .Distinct()
            .OrderBy(id => id)
            .ToList();
    }

    public static bool CanTransition(
        IEnumerable<WorkflowTransition> transitions, int fromStatusId, int toStatusId, string? roleName = null)
        => AllowedNextStatuses(transitions, fromStatusId, roleName).Contains(toStatusId);

    /// <summary>校验流转并抛出业务异常（message 用于返回给前端）。</summary>
    public static void EnsureCanTransition(
        IEnumerable<WorkflowTransition> transitions, int fromStatusId, int toStatusId,
        string fromStatusName, string toStatusName, string? roleName = null)
    {
        if (!CanTransition(transitions, fromStatusId, toStatusId, roleName))
            throw new Common.BusinessException(
                400, $"不允许从「{fromStatusName}」流转到「{toStatusName}」（当前工作流未配置该流转）");
    }
}