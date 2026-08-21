using FluentAssertions;
using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Application.Services;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Entities;
using HkSzBim.Domain.Enums;
using NSubstitute;

namespace HkSzBim.Tests;

public class TaskServiceTests
{
    private static (ITaskRepository Tasks, IProjectRepository Projects, IReadinessService Readiness, IAssigneeValidator Assignee) Mocks()
    {
        var tasks = Substitute.For<ITaskRepository>();
        var projects = Substitute.For<IProjectRepository>();
        var readiness = Substitute.For<IReadinessService>();
        var assignee = Substitute.For<IAssigneeValidator>();
        return (tasks, projects, readiness, assignee);
    }

    [Fact]
    public async Task CreateAsync_齐备度不足95_抛409业务异常()
    {
        var (tasks, projects, readiness, assignee) = Mocks();
        projects.GetByIdAsync(1, default).Returns(new Project { Id = 1, Identifier = "DEMO-001" });
        readiness.GetReadinessAsync(1, default)
            .Returns(new ProjectReadinessDto { Readiness = 60, GatePassed = false });

        var service = new TaskService(tasks, projects, readiness, assignee);

        var act = () => service.CreateAsync(
            new CreateTaskRequest { ProjectId = 1, Title = "建模任务" }, Guid.NewGuid());

        await act.Should().ThrowAsync<BusinessException>()
            .Where(e => e.StatusCode == 409 && e.Message.Contains("资料齐备度未达95%"));
    }

    [Fact]
    public async Task CreateAsync_齐备度通过_创建任务并记录当时值()
    {
        var (tasks, projects, readiness, assignee) = Mocks();
        projects.GetByIdAsync(1, default).Returns(new Project { Id = 1, Identifier = "DEMO-001", Name = "示例项目" });
        readiness.GetReadinessAsync(1, default)
            .Returns(new ProjectReadinessDto { Readiness = 100, GatePassed = true });

        var service = new TaskService(tasks, projects, readiness, assignee);

        var card = await service.CreateAsync(
            new CreateTaskRequest { ProjectId = 1, Title = "建模任务", SlaDeadline = DateTime.UtcNow.AddDays(7) },
            Guid.NewGuid());

        card.DocReadinessGateOk.Should().BeTrue();
        card.ReadinessAtCreation.Should().Be(100);
        card.StatusName.Should().Be("Todo");
        card.Project.Should().NotBeNull();
        card.Project!.Code.Should().Be("DEMO-001");
    }

    [Fact]
    public async Task CreateAsync_项目不存在_抛404()
    {
        var (tasks, projects, readiness, assignee) = Mocks();
        projects.GetByIdAsync(1, default).Returns((Project?)null);

        var service = new TaskService(tasks, projects, readiness, assignee);

        var act = () => service.CreateAsync(
            new CreateTaskRequest { ProjectId = 1, Title = "任务" }, Guid.NewGuid());

        await act.Should().ThrowAsync<BusinessException>().Where(e => e.StatusCode == 404);
    }

    [Fact]
    public async Task AssignAsync_非深圳团队角色_抛400()
    {
        var (tasks, projects, readiness, assignee) = Mocks();
        tasks.GetByIdAsync(1, default).Returns(new TaskItem { Id = 1, ProjectId = 1, Title = "任务" });
        assignee.FindAsync(Arg.Any<Guid>(), default)
            .Returns(new AssigneeInfo { UserId = Guid.NewGuid(), DisplayName = "香港经理", Role = Roles.HkManager });

        var service = new TaskService(tasks, projects, readiness, assignee);

        var act = () => service.AssignAsync(1, Guid.NewGuid());

        await act.Should().ThrowAsync<BusinessException>().Where(e => e.StatusCode == 400);
    }

    [Fact]
    public async Task AssignAsync_执行人不存在_抛404()
    {
        var (tasks, projects, readiness, assignee) = Mocks();
        tasks.GetByIdAsync(1, default).Returns(new TaskItem { Id = 1, ProjectId = 1, Title = "任务" });
        assignee.FindAsync(Arg.Any<Guid>(), default).Returns((AssigneeInfo?)null);

        var service = new TaskService(tasks, projects, readiness, assignee);

        var act = () => service.AssignAsync(1, Guid.NewGuid());

        await act.Should().ThrowAsync<BusinessException>().Where(e => e.StatusCode == 404);
    }

    [Fact]
    public async Task AssignAsync_深圳成员_指派成功()
    {
        var (tasks, projects, readiness, assignee) = Mocks();
        var szId = Guid.NewGuid();
        tasks.GetByIdAsync(1, default).Returns(new TaskItem { Id = 1, ProjectId = 1, Title = "任务" });
        projects.GetByIdAsync(1, default).Returns(new Project { Id = 1, Identifier = "DEMO-001" });
        assignee.FindAsync(szId, default)
            .Returns(new AssigneeInfo { UserId = szId, DisplayName = "深圳建模", Role = Roles.SzMember });

        var service = new TaskService(tasks, projects, readiness, assignee);

        var card = await service.AssignAsync(1, szId);

        card.AssignedToId.Should().Be(szId);
        card.AssigneeName.Should().Be("深圳建模");
    }

    [Fact]
    public async Task ChangeStatusAsync_非法流转_抛400()
    {
        var (tasks, projects, readiness, assignee) = Mocks();
        tasks.GetByIdAsync(1, default).Returns(new TaskItem { Id = 1, ProjectId = 1, Title = "任务", TaskStatus = TaskState.Todo });

        var service = new TaskService(tasks, projects, readiness, assignee);

        var act = () => service.ChangeStatusAsync(1, TaskState.Done);

        await act.Should().ThrowAsync<BusinessException>().Where(e => e.StatusCode == 400);
    }

    [Fact]
    public async Task ChangeStatusAsync_合法流转_状态更新()
    {
        var (tasks, projects, readiness, assignee) = Mocks();
        var task = new TaskItem { Id = 1, ProjectId = 1, Title = "任务", TaskStatus = TaskState.Todo };
        tasks.GetByIdAsync(1, default).Returns(task);
        projects.GetByIdAsync(1, default).Returns(new Project { Id = 1, Identifier = "DEMO-001" });

        var service = new TaskService(tasks, projects, readiness, assignee);

        var card = await service.ChangeStatusAsync(1, TaskState.InProgress);

        card.TaskStatus.Should().Be(TaskState.InProgress);
        card.StatusName.Should().Be("InProgress");
        task.TaskStatus.Should().Be(TaskState.InProgress);
    }

    [Fact]
    public async Task GetAsync_任务不存在_返回null()
    {
        var (tasks, projects, readiness, assignee) = Mocks();
        tasks.GetByIdAsync(1, default).Returns((TaskItem?)null);

        var service = new TaskService(tasks, projects, readiness, assignee);

        var card = await service.GetAsync(1);

        card.Should().BeNull();
    }
}