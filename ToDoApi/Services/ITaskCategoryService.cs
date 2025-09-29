using ToDoApi.DTOs;

namespace ToDoApi.Services;

public interface ITaskCategoryService
{
    Task<IReadOnlyCollection<TaskCategoryDto>> GetAllAsync(CancellationToken cancellationToken = default);
}