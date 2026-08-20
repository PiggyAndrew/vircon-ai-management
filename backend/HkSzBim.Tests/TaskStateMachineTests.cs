using FluentAssertions;
using HkSzBim.Application.Services;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Tests;

public class TaskStateMachineTests
{
    [Theory]
    [InlineData(TaskState.Todo, TaskState.InProgress, true)]
    [InlineData(TaskState.InProgress, TaskState.Review, true)]
    [InlineData(TaskState.Review, TaskState.Done, true)]
    [InlineData(TaskState.Todo, TaskState.Done, false)]
    [InlineData(TaskState.Review, TaskState.InProgress, false)]
    [InlineData(TaskState.Done, TaskState.Todo, false)]
    public void CanTransition_常规流转_应如预期(TaskState from, TaskState to, bool expected)
    {
        TaskStateMachine.CanTransition(from, to).Should().Be(expected);
    }

    [Theory]
    [InlineData(TaskState.Todo)]
    [InlineData(TaskState.InProgress)]
    [InlineData(TaskState.Review)]
    [InlineData(TaskState.Done)]
    public void CanTransition_任意状态到Blocked_应允许(TaskState from)
    {
        TaskStateMachine.CanTransition(from, TaskState.Blocked).Should().BeTrue();
    }

    [Theory]
    [InlineData(TaskState.Todo)]
    [InlineData(TaskState.InProgress)]
    [InlineData(TaskState.Review)]
    [InlineData(TaskState.Done)]
    public void CanTransition_Blocked返回原状态_应允许(TaskState target)
    {
        TaskStateMachine.CanTransition(TaskState.Blocked, target).Should().BeTrue();
    }

    [Fact]
    public void GetAllowedNext_应返回允许的下一状态()
    {
        TaskStateMachine.GetAllowedNext(TaskState.Todo).Should().BeEquivalentTo(
            new[] { TaskState.InProgress, TaskState.Blocked });
    }
}