using HkSzBim.Application.DTOs;
using HkSzBim.Domain.Entities;
using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.Interfaces;

public interface ITaskRepository
{
    Task<IReadOnlyList<TaskItem>> QueryAsync(TaskListQuery query, CancellationToken ct = default);
    Task<TaskItem?> GetByIdAsync(int id, CancellationToken ct = default);
    Task AddAsync(TaskItem task, CancellationToken ct = default);
    Task UpdateAsync(TaskItem task, CancellationToken ct = default);
}

public interface IAssigneeValidator
{
    Task<AssigneeInfo?> FindAsync(Guid userId, CancellationToken ct = default);
}

public interface ITaskService
{
    Task<IReadOnlyList<TaskCardDto>> ListAsync(TaskListQuery query, CancellationToken ct = default);
    Task<TaskCardDto?> GetAsync(int id, CancellationToken ct = default);
    Task<TaskCardDto> CreateAsync(CreateTaskRequest request, Guid createdBy, CancellationToken ct = default);
    Task<TaskCardDto> UpdateAsync(int id, UpdateTaskRequest request, CancellationToken ct = default);
    Task<TaskCardDto> AssignAsync(int id, Guid assigneeId, CancellationToken ct = default);
    Task<TaskCardDto> ChangeStatusAsync(int id, TaskState target, CancellationToken ct = default);
}