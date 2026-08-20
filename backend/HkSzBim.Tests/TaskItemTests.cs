using FluentAssertions;
using HkSzBim.Domain.Entities;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Tests;

public class TaskItemTests
{
    [Fact]
    public void IsOverdue_SlaDeadline已过且未完成_应返回true()
    {
        var task = new TaskItem
        {
            SlaDeadline = DateTime.UtcNow.AddDays(-1),
            TaskStatus = TaskState.InProgress
        };

        task.IsOverdue.Should().BeTrue();
    }

    [Fact]
    public void IsOverdue_SlaDeadline已过但已完成_应返回false()
    {
        var task = new TaskItem
        {
            SlaDeadline = DateTime.UtcNow.AddDays(-1),
            TaskStatus = TaskState.Done
        };

        task.IsOverdue.Should().BeFalse();
    }

    [Fact]
    public void IsOverdue_SlaDeadline未到_应返回false()
    {
        var task = new TaskItem
        {
            SlaDeadline = DateTime.UtcNow.AddDays(1),
            TaskStatus = TaskState.Todo
        };

        task.IsOverdue.Should().BeFalse();
    }
}
