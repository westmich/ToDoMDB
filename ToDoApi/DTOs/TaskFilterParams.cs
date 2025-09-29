using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc;
using ToDoApi.Models;

namespace ToDoApi.DTOs;

public class TaskFilterParams
{
    public bool? IsCompleted { get; set; }

    public TaskPriority? Priority { get; set; }

    [FromQuery(Name = "tags")]
    public List<string> Tags { get; set; } = new();

    public DateTime? DueBefore { get; set; }

    public DateTime? DueAfter { get; set; }

    public string? Search { get; set; }

    public string? TaskCategoryId { get; set; }

    [Range(1, int.MaxValue)]
    [DefaultValue(1)]
    public int Page { get; set; } = 1;

    [Range(1, 200)]
    [DefaultValue(50)]
    public int PageSize { get; set; } = 50;
}