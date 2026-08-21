using HkSzBim.Application.Common;
using HkSzBim.Application.DTOs;
using HkSzBim.Application.Interfaces;
using HkSzBim.Domain.Constants;
using HkSzBim.Domain.Entities;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _tasks;
    private readonly IProjectRepository _projects;
    private readonly IReadinessService _readiness;
    private readonly IAssigneeValidator _assignees;

    public TaskService(
        ITaskRepository tasks,
        IProjectRepository projects,
        IReadinessService readiness,
        IAssigneeValidator assignees)
    {
        _tasks = tasks;
        _projects = projects;
        _readiness = readiness;
        _assignees = assignees;
    }

    public async Task<IReadOnlyList<TaskCardDto>> ListAsync(TaskListQuery query, CancellationToken ct = default)
    {
        var tasks = await _tasks.QueryAsync(query, ct);
        var result = new List<TaskCardDto>(tasks.Count);
        foreach (var task in tasks)
            result.Add(await BuildCardAsync(task, ct));

        return result;
    }

    public async Task<TaskCardDto?> GetAsync(int id, CancellationToken ct = default)
    {
        var task = await _tasks.GetByIdAsync(id, ct);
        if (task is null) return null;

        return await BuildCardAsync(task, ct);
    }

    public async Task<TaskCardDto> CreateAsync(CreateTaskRequest request, Guid createdBy, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(request.Title))
            throw new BusinessException(400, "任务标题不能为空");

        var project = await _projects.GetByIdAsync(request.ProjectId, ct);
        if (project is null)
            throw new BusinessException(404, "项目不存在");

        var readiness = await _readiness.GetReadinessAsync(request.ProjectId, ct);
        if (!readiness.GatePassed)
            throw new BusinessException(409, "资料齐备度未达95%，禁止派单");

        if (request.SlaDeadline == default)
            throw new BusinessException(400, "SLA 截止时间不能为空");

        var task = new TaskItem
        {
            ProjectId = request.ProjectId,
            Title = request.Title,
            Description = request.Description,
            StdHours = request.StdHours,
            SlaDeadline = request.SlaDeadline,
            TaskStatus = TaskState.Todo,
            DocReadinessGateOk = readiness.GatePassed,
            ReadinessAtCreation = readiness.Readiness,
            CreatedAt = DateTime.UtcNow
        };

        await _tasks.AddAsync(task, ct);
        return await BuildCardAsync(task, ct);
    }

    public async Task<TaskCardDto> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken ct = default)
    {
        var task = await _tasks.GetByIdAsync(id, ct);
        if (task is null)
            throw new BusinessException(404, "任务不存在");

        if (!string.IsNullOrWhiteSpace(request.Title))
            task.Title = request.Title;
        if (request.Description is not null)
            task.Description = request.Description;
        if (request.StdHours.HasValue)
            task.StdHours = request.StdHours.Value;
        if (request.SlaDeadline.HasValue)
            task.SlaDeadline = request.SlaDeadline.Value;

        await _tasks.UpdateAsync(task, ct);
        return await BuildCardAsync(task, ct);
    }

    public async Task<TaskCardDto> AssignAsync(int id, Guid assigneeId, CancellationToken ct = default)
    {
        var task = await _tasks.GetByIdAsync(id, ct);
        if (task is null)
            throw new BusinessException(404, "任务不存在");

        var assignee = await _assignees.FindAsync(assigneeId, ct);
        if (assignee is null)
            throw new BusinessException(404, "执行人不存在");
        if (assignee.Role != Roles.SzMember)
            throw new BusinessException(400, "执行人必须是深圳团队角色（SzMember）");

        task.AssignedToId = assigneeId;
        await _tasks.UpdateAsync(task, ct);
        return await BuildCardAsync(task, ct);
    }

    public async Task<TaskCardDto> ChangeStatusAsync(int id, TaskState target, CancellationToken ct = default)
    {
        var task = await _tasks.GetByIdAsync(id, ct);
        if (task is null)
            throw new BusinessException(404, "任务不存在");

        if (!TaskStateMachine.CanTransition(task.TaskStatus, target))
            throw new BusinessException(400, $"非法状态流转：{task.TaskStatus} → {target} 不允许");

        task.TaskStatus = target;
        await _tasks.UpdateAsync(task, ct);
        return await BuildCardAsync(task, ct);
    }

    private async Task<TaskCardDto> BuildCardAsync(TaskItem task, CancellationToken ct = default)
    {
        var project = task.ProjectId > 0
            ? await _projects.GetByIdAsync(task.ProjectId, ct)
            : null;

        AssigneeInfo? assignee = null;
        if (task.AssignedToId.HasValue)
            assignee = await _assignees.FindAsync(task.AssignedToId.Value, ct);

        return new TaskCardDto
        {
            Id = task.Id,
            ProjectId = task.ProjectId,
            Title = task.Title,
            Description = task.Description,
            StdHours = task.StdHours,
            AssignedToId = task.AssignedToId,
            AssigneeName = assignee?.DisplayName,
            TaskStatus = task.TaskStatus,
            StatusName = task.TaskStatus.ToString(),
            SlaDeadline = task.SlaDeadline,
            DocReadinessGateOk = task.DocReadinessGateOk,
            ReadinessAtCreation = task.ReadinessAtCreation,
            CreatedAt = task.CreatedAt,
            IsOverdue = task.IsOverdue,
            Project = project is null
                ? null
                : new ProjectBriefDto { ProjectId = project.Id, Code = project.Identifier, Name = project.Name }
        };
    }
}