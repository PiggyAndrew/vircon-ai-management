using HkSzBim.Application.DTOs;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.Services;

/// <summary>
/// 资源仪表盘 7 指标纯计算器（不碰外部依赖，便于单元测试）。
/// 逾期口径与 TaskItem.IsOverdue 一致：SlaDeadline &lt; now 且未 Done。
/// </summary>
public static class ResourceMetricsCalculator
{
    public static ResourceMetricsDto Compute(ResourceMetricsInput input)
    {
        var teamNames = input.Teams.ToDictionary(t => t.TeamId, t => t.TeamName);
        var tasksByUser = input.Tasks
            .GroupBy(t => t.AssignedToId)
            .ToDictionary(g => g.Key, g => g.ToList());

        var members = new List<MemberResourceMetricsDto>();
        foreach (var member in input.Members)
        {
            tasksByUser.TryGetValue(member.UserId, out var tasks);
            members.Add(BuildMember(member, tasks ?? [], teamNames, input.Now));
        }

        var teams = input.Teams
            .Select(team =>
            {
                var teamMembers = members.Where(m => m.TeamId == team.TeamId).ToList();
                return new TeamResourceSummaryDto
                {
                    TeamId = team.TeamId,
                    TeamName = team.TeamName,
                    Kind = team.Kind.ToString(),
                    PairTeamId = team.PairTeamId,
                    MemberCount = teamMembers.Count,
                    ActiveTaskCount = teamMembers.Sum(m => m.ActiveTaskCount),
                    AssignedHours = teamMembers.Sum(m => m.AssignedHours),
                    TotalTaskCount = teamMembers.Sum(m => m.TotalTaskCount),
                    OverdueCount = teamMembers.Sum(m => m.OverdueCount),
                    CompletedCount = teamMembers.Sum(m => m.CompletedCount),
                    CompletionRate = teamMembers.Count == 0 || teamMembers.Sum(m => m.TotalTaskCount) == 0
                        ? 0
                        : (double)teamMembers.Sum(m => m.CompletedCount) / teamMembers.Sum(m => m.TotalTaskCount)
                };
            })
            .ToList();

        return new ResourceMetricsDto
        {
            GeneratedAt = input.Now,
            Teams = teams,
            Members = members
        };
    }

    private static MemberResourceMetricsDto BuildMember(
        ResourceMemberInput member,
        IReadOnlyList<ResourceTaskInput> tasks,
        IReadOnlyDictionary<int, string> teamNames,
        DateTime now)
    {
        var active = tasks.Where(t => t.TaskStatus != TaskState.Done).ToList();

        return new MemberResourceMetricsDto
        {
            UserId = member.UserId,
            DisplayName = member.DisplayName,
            Role = member.Role,
            TeamId = member.TeamId,
            TeamName = member.TeamId.HasValue && teamNames.TryGetValue(member.TeamId.Value, out var name) ? name : null,
            Skills = member.Skills,
            ActiveTaskCount = active.Count,
            AssignedHours = active.Sum(t => t.StdHours),
            TotalTaskCount = tasks.Count,
            OverdueCount = tasks.Count(t => IsOverdue(t, now)),
            CompletedCount = tasks.Count(t => t.TaskStatus == TaskState.Done),
            CompletionRate = tasks.Count == 0 ? 0 : (double)tasks.Count(t => t.TaskStatus == TaskState.Done) / tasks.Count,
            SkillMatchRate = null // P1 任务无技能要求字段，见 DTO 注释
        };
    }

    private static bool IsOverdue(ResourceTaskInput task, DateTime now) =>
        task.SlaDeadline < now && task.TaskStatus != TaskState.Done;
}
