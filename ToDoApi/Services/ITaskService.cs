using ToDoApi.DTOs;

namespace ToDoApi.Services;

public interface ITaskService
{
    Task<PagedResult<TaskResponseDto>> GetAsync(TaskFilterParams filterParams, CancellationToken cancellationToken = default);

    Task<TaskResponseDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default);

    Task<TaskResponseDto> CreateAsync(TaskCreateDto dto, CancellationToken cancellationToken = default);

    Task<TaskResponseDto?> UpdateAsync(string id, TaskUpdateDto dto, CancellationToken cancellationToken = default);

    Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default);

    Task<bool> SetCompletionAsync(string id, bool isCompleted, CancellationToken cancellationToken = default);
}