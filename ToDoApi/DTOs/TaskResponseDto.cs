using ToDoApi.Models;

namespace ToDoApi.DTOs;

public class TaskResponseDto
{
    public string Id { get; set; } = string.Empty;

    public string Title { get; set; } = string.Empty;

    public string? Description { get; set; }

    public DateTime? DueDate { get; set; }

    public TaskPriority Priority { get; set; }

    public List<string> Tags { get; set; } = new();

    public bool IsCompleted { get; set; }

    public DateTime CreatedAt { get; set; }

    public DateTime UpdatedAt { get; set; }

    public string? TaskCategoryId { get; set; }

    public TaskCategoryDto? Category { get; set; }
}