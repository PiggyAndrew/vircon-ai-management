using HkSzBim.Domain.Enums;

namespace HkSzBim.Application.Services;

public static class TaskStateMachine
{
    private static readonly IReadOnlyDictionary<TaskState, TaskState[]> AllowedTransitions = new Dictionary<TaskState, TaskState[]>
    {
        [TaskState.Todo] = [TaskState.InProgress, TaskState.Blocked],
        [TaskState.InProgress] = [TaskState.Review, TaskState.Blocked],
        [TaskState.Review] = [TaskState.Done, TaskState.Blocked],
        [TaskState.Done] = [TaskState.Blocked],
        [TaskState.Blocked] = [TaskState.Todo, TaskState.InProgress, TaskState.Review, TaskState.Done]
    };

    public static bool CanTransition(TaskState from, TaskState to) =>
        AllowedTransitions.TryGetValue(from, out var next) && next.Contains(to);

    public static IReadOnlyCollection<TaskState> GetAllowedNext(TaskState from) =>
        AllowedTransitions.TryGetValue(from, out var next) ? next : [];
}