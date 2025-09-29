using ToDoApi.Models;

namespace ToDoApi.Repositories;

public class TaskQueryOptions
{
    public bool? IsCompleted { get; set; }

    public TaskPriority? Priority { get; set; }

    public List<string> Tags { get; set; } = new();

    public DateTime? DueBefore { get; set; }

    public DateTime? DueAfter { get; set; }

    public string? Search { get; set; }

    public string? TaskCategoryId { get; set; }

    public int Page { get; set; } = 1;

    public int PageSize { get; set; } = 50;
}