using ToDoApi.Models;

namespace ToDoApi.DTOs;

public class TaskUpdateDto
{
    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public TaskPriority Priority { get; set; } = TaskPriority.Medium;

    public List<string> Tags { get; set; } = new();

    public string? TaskCategoryId { get; set; }

    public bool IsCompleted { get; set; }
}