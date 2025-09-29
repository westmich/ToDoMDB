using ToDoApi.Models;

namespace ToDoApi.Repositories;

public interface ITaskCategoryRepository
{
    Task<IReadOnlyCollection<TaskCategory>> GetAllAsync(CancellationToken cancellationToken = default);

    Task<Dictionary<string, TaskCategory>> GetByIdsAsync(IEnumerable<string> ids, CancellationToken cancellationToken = default);
}