namespace ToDoApi.DTOs;

public class TaskCategoryDto
{
    public string Id { get; set; } = string.Empty;

    public string Name { get; set; } = string.Empty;

    public int Order { get; set; }
}