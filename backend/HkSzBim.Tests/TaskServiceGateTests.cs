using FluentAssertions;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Application.Services;
using HkSzBim.Domain.Entities;
using HkSzBim.Domain.Enums;
using NSubstitute;

namespace HkSzBim.Tests;

public class TaskServiceGateTests
{
    [Fact]
    public async Task CreateAsync_齐备度未达95_应抛409业务异常()
    {
        var tasks = Substitute.For<ITaskRepository>();
        var projects = Substitute.For<IProjectRepository>();
        projects.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new Project { Id = 1, Identifier = "P1", Name = "项目1" });
        var readiness = Substitute.For<IReadinessService>();
        readiness.GetReadinessAsync(1, Arg.Any<CancellationToken>())
            .Returns(new ProjectReadinessDto { ProjectId = 1, Readiness = 60, GatePassed = false });

        var service = new TaskService(tasks, projects, readiness, Substitute.For<IAssigneeValidator>());

        var act = () => service.CreateAsync(new CreateTaskRequest
        {
            ProjectId = 1,
            Title = "任务",
            SlaDeadline = DateTime.UtcNow.AddDays(1)
        }, Guid.NewGuid());

        await act.Should().ThrowAsync<BusinessException>()
            .Where(e => e.StatusCode == 409 && e.Message.Contains("95%"));
        await tasks.DidNotReceive().AddAsync(Arg.Any<TaskItem>(), Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task CreateAsync_齐备度达标_应写入齐备度当时值()
    {
        var tasks = Substitute.For<ITaskRepository>();
        var projects = Substitute.For<IProjectRepository>();
        projects.GetByIdAsync(1, Arg.Any<CancellationToken>())
            .Returns(new Project { Id = 1, Identifier = "P1", Name = "项目1" });
        var readiness = Substitute.For<IReadinessService>();
        readiness.GetReadinessAsync(1, Arg.Any<CancellationToken>())
            .Returns(new ProjectReadinessDto { ProjectId = 1, Readiness = 100, GatePassed = true });

        var service = new TaskService(tasks, projects, readiness, Substitute.For<IAssigneeValidator>());

        await service.CreateAsync(new CreateTaskRequest
        {
            ProjectId = 1,
            Title = "任务",
            SlaDeadline = DateTime.UtcNow.AddDays(1)
        }, Guid.NewGuid());

        await tasks.Received(1).AddAsync(
            Arg.Is<TaskItem>(t => t.DocReadinessGateOk && t.ReadinessAtCreation == 100),
            Arg.Any<CancellationToken>());
    }

    [Fact]
    public async Task AssignAsync_非深圳角色_应抛400()
    {
        var tasks = Substitute.For<ITaskRepository>();
        tasks.GetByIdAsync(5, Arg.Any<CancellationToken>())
            .Returns(new TaskItem { Id = 5, ProjectId = 1, Title = "t", TaskStatus = TaskState.Todo });
        var assignee = Substitute.For<IAssigneeValidator>();
        assignee.FindAsync(Arg.Any<Guid>(), Arg.Any<CancellationToken>())
            .Returns(new AssigneeInfo { UserId = Guid.NewGuid(), DisplayName = "x", Role = "HkManager" });

        var service = new TaskService(tasks, Substitute.For<IProjectRepository>(), Substitute.For<IReadinessService>(), assignee);

        var act = () => service.AssignAsync(5, Guid.NewGuid());

        await act.Should().ThrowAsync<BusinessException>().Where(e => e.StatusCode == 400);
    }
}