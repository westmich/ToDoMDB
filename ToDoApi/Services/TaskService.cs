using AutoMapper;
using MongoDB.Bson;
using ToDoApi.DTOs;
using ToDoApi.Models;
using ToDoApi.Repositories;

namespace ToDoApi.Services;

public class TaskService : ITaskService
{
    private readonly ITaskRepository _taskRepository;
    private readonly ITaskCategoryRepository _categoryRepository;
    private readonly IMapper _mapper;

    public TaskService(
        ITaskRepository taskRepository,
        ITaskCategoryRepository categoryRepository,
        IMapper mapper)
    {
        _taskRepository = taskRepository;
        _categoryRepository = categoryRepository;
        _mapper = mapper;
    }

    public async Task<PagedResult<TaskResponseDto>> GetAsync(TaskFilterParams filterParams, CancellationToken cancellationToken = default)
    {
        var options = new TaskQueryOptions
        {
            IsCompleted = filterParams.IsCompleted,
            Priority = filterParams.Priority,
            Tags = filterParams.Tags ?? new List<string>(),
            DueBefore = filterParams.DueBefore,
            DueAfter = filterParams.DueAfter,
            Search = filterParams.Search,
            TaskCategoryId = filterParams.TaskCategoryId,
            Page = filterParams.Page,
            PageSize = filterParams.PageSize
        };

        var (items, totalCount) = await _taskRepository.SearchAsync(options, cancellationToken);

        var categoryIds = items
            .Where(x => !string.IsNullOrWhiteSpace(x.TaskCategoryId))
            .Select(x => x.TaskCategoryId!)
            .Distinct()
            .ToList();

        var categoryLookup = await _categoryRepository.GetByIdsAsync(categoryIds, cancellationToken);

        var mapped = items.Select(item => MapToResponse(item, categoryLookup)).ToList();

        return new PagedResult<TaskResponseDto>
        {
            Items = mapped,
            TotalCount = totalCount,
            Page = options.Page,
            PageSize = options.PageSize
        };
    }

    public async Task<TaskResponseDto?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        var task = await _taskRepository.GetByIdAsync(id, cancellationToken);
        if (task is null)
        {
            return null;
        }

        var categoryLookup = await _categoryRepository.GetByIdsAsync(new[] { task.TaskCategoryId ?? string.Empty }, cancellationToken);
        return MapToResponse(task, categoryLookup);
    }

    public async Task<TaskResponseDto> CreateAsync(TaskCreateDto dto, CancellationToken cancellationToken = default)
    {
        var task = _mapper.Map<TaskItem>(dto);
        task.Id = ObjectId.GenerateNewId().ToString();
        task.CreatedAt = DateTime.UtcNow;
        task.UpdatedAt = task.CreatedAt;
        task.IsCompleted = false;
        task.Tags = NormalizeTags(dto.Tags);

        await _taskRepository.CreateAsync(task, cancellationToken);

        var categoryLookup = await _categoryRepository.GetByIdsAsync(new[] { task.TaskCategoryId ?? string.Empty }, cancellationToken);
        return MapToResponse(task, categoryLookup);
    }

    public async Task<TaskResponseDto?> UpdateAsync(string id, TaskUpdateDto dto, CancellationToken cancellationToken = default)
    {
        var existing = await _taskRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return null;
        }

        _mapper.Map(dto, existing);
    existing.Tags = NormalizeTags(dto.Tags);

        var success = await _taskRepository.UpdateAsync(existing, cancellationToken);
        if (!success)
        {
            return null;
        }

        var categoryLookup = await _categoryRepository.GetByIdsAsync(new[] { existing.TaskCategoryId ?? string.Empty }, cancellationToken);
        return MapToResponse(existing, categoryLookup);
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _taskRepository.DeleteAsync(id, cancellationToken);
    }

    public async Task<bool> SetCompletionAsync(string id, bool isCompleted, CancellationToken cancellationToken = default)
    {
        var existing = await _taskRepository.GetByIdAsync(id, cancellationToken);
        if (existing is null)
        {
            return false;
        }

    existing.IsCompleted = isCompleted;

        return await _taskRepository.UpdateAsync(existing, cancellationToken);
    }

    private TaskResponseDto MapToResponse(TaskItem item, IReadOnlyDictionary<string, TaskCategory> categoryLookup)
    {
        var response = _mapper.Map<TaskResponseDto>(item);
        if (!string.IsNullOrWhiteSpace(item.TaskCategoryId) && categoryLookup.TryGetValue(item.TaskCategoryId, out var category))
        {
            response.Category = _mapper.Map<TaskCategoryDto>(category);
        }

        return response;
    }

    private static List<string> NormalizeTags(IEnumerable<string> tags)
    {
        return tags
            .Where(tag => !string.IsNullOrWhiteSpace(tag))
            .Select(tag => tag.Trim())
            .Where(tag => tag.Length > 0)
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();
    }
}