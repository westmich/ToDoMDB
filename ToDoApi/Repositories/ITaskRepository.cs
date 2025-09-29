using ToDoApi.Models;

namespace ToDoApi.Repositories;

public interface ITaskRepository
{
    Task<(IReadOnlyCollection<TaskItem> Items, long TotalCount)> SearchAsync(TaskQueryOptions options, CancellationToken cancellationToken = default);

    Task<TaskItem?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    Task CreateAsync(TaskItem task, CancellationToken cancellationToken = default);

    Task<bool> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);
}