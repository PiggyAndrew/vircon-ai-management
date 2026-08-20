using FluentAssertions;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Services;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Tests;

public class ResourceMetricsCalculatorTests
{
    private static readonly Guid Sz1 = Guid.NewGuid();
    private static readonly Guid Sz2 = Guid.NewGuid();
    private static readonly DateTime Now = new(2026, 8, 20, 12, 0, 0);

    private static ResourceMetricsInput Input(
        IReadOnlyList<ResourceMemberInput>? members = null,
        IReadOnlyList<ResourceTaskInput>? tasks = null,
        IReadOnlyList<ResourceTeamInput>? teams = null) => new()
    {
        Now = Now,
        Teams = teams ?? new List<ResourceTeamInput>
        {
            new() { TeamId = 2, TeamName = "SZ-01", Kind = TeamKind.Sz, PairTeamId = 1 }
        },
        Members = members ?? new List<ResourceMemberInput>
        {
            new() { UserId = Sz1, DisplayName = "深圳建模", Role = "SzMember", TeamId = 2, Skills = new List<string> { "Revit" } },
            new() { UserId = Sz2, DisplayName = "深圳机电", Role = "SzMember", TeamId = 2 }
        },
        Tasks = tasks ?? new List<ResourceTaskInput>()
    };

    private static ResourceTaskInput Task(
        Guid user, TaskState status, DateTime deadline, decimal hours = 8m) => new()
    {
        AssignedToId = user,
        TaskStatus = status,
        SlaDeadline = deadline,
        StdHours = hours
    };

    [Fact]
    public void Compute_多任务成员_七指标计算正确()
    {
        var tasks = new List<ResourceTaskInput>
        {
            // Sz1：2 完成 + 1 在手(逾期) + 1 在手(未到期)
            Task(Sz1, TaskState.Done, Now.AddDays(-10), 8m),
            Task(Sz1, TaskState.Done, Now.AddDays(-5), 4m),
            Task(Sz1, TaskState.Todo, Now.AddDays(-1), 6m),   // 逾期
            Task(Sz1, TaskState.InProgress, Now.AddDays(3), 10m)
        };

        var result = ResourceMetricsCalculator.Compute(Input(tasks: tasks));
        var m = result.Members.Single(x => x.UserId == Sz1);

        m.TotalTaskCount.Should().Be(4);
        m.CompletedCount.Should().Be(2);
        m.ActiveTaskCount.Should().Be(2);
        m.OverdueCount.Should().Be(1);
        m.CompletionRate.Should().BeApproximately(0.5, 0.0001);
        m.AssignedHours.Should().Be(16m); // 6 + 10，已完成不计负荷
        m.SkillMatchRate.Should().BeNull();
        m.TeamName.Should().Be("SZ-01");
    }

    [Fact]
    public void Compute_无任务成员_指标全零且完成率为0()
    {
        var result = ResourceMetricsCalculator.Compute(Input());
        var m = result.Members.Single(x => x.UserId == Sz2);

        m.TotalTaskCount.Should().Be(0);
        m.CompletedCount.Should().Be(0);
        m.ActiveTaskCount.Should().Be(0);
        m.OverdueCount.Should().Be(0);
        m.CompletionRate.Should().Be(0);
        m.AssignedHours.Should().Be(0m);
    }

    [Fact]
    public void Compute_已完成的逾期任务_不计入逾期数()
    {
        var tasks = new List<ResourceTaskInput>
        {
            Task(Sz1, TaskState.Done, Now.AddDays(-3), 8m)  // deadline 已过但已完成
        };

        var result = ResourceMetricsCalculator.Compute(Input(tasks: tasks));
        var m = result.Members.Single(x => x.UserId == Sz1);

        m.OverdueCount.Should().Be(0);
        m.CompletedCount.Should().Be(1);
        m.ActiveTaskCount.Should().Be(0);
    }

    [Fact]
    public void Compute_团队汇总_按成员聚合()
    {
        var tasks = new List<ResourceTaskInput>
        {
            Task(Sz1, TaskState.Done, Now.AddDays(10), 8m),
            Task(Sz1, TaskState.Todo, Now.AddDays(-2), 4m),   // 逾期
            Task(Sz2, TaskState.InProgress, Now.AddDays(5), 6m)
        };

        var result = ResourceMetricsCalculator.Compute(Input(tasks: tasks));
        var team = result.Teams.Single(t => t.TeamId == 2);

        team.MemberCount.Should().Be(2);
        team.TotalTaskCount.Should().Be(3);
        team.CompletedCount.Should().Be(1);
        team.ActiveTaskCount.Should().Be(2);
        team.OverdueCount.Should().Be(1);
        team.CompletionRate.Should().BeApproximately(1.0 / 3, 0.0001);
        team.AssignedHours.Should().Be(10m);
        team.Kind.Should().Be("Sz");
    }
}
