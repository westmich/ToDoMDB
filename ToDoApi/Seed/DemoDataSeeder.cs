using Microsoft.Extensions.Logging;
using MongoDB.Driver;
using MongoDB.Bson;
using ToDoApi.Data;
using ToDoApi.Models;

namespace ToDoApi.Seed;

public class DemoDataSeeder
{
    private readonly IMongoDbContext _context;
    private readonly ILogger<DemoDataSeeder> _logger;

    public DemoDataSeeder(IMongoDbContext context, ILogger<DemoDataSeeder> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        await EnsureCategoriesAsync(cancellationToken);
        await EnsureTasksAsync(cancellationToken);
    }

    public async Task ResetAsync(CancellationToken cancellationToken = default)
    {
        _logger.LogInformation("Resetting demo data...");

        await _context.Tasks.DeleteManyAsync(Builders<TaskItem>.Filter.Empty, cancellationToken);
        await _context.Categories.DeleteManyAsync(Builders<TaskCategory>.Filter.Empty, cancellationToken);

        await SeedAsync(cancellationToken);
    }

    private async Task EnsureCategoriesAsync(CancellationToken cancellationToken)
    {
        var existingCount = await _context.Categories.CountDocumentsAsync(Builders<TaskCategory>.Filter.Empty, cancellationToken: cancellationToken);
        if (existingCount > 0)
        {
            return;
        }

        var categories = new List<TaskCategory>
        {
            CreateCategory("Work", 1),
            CreateCategory("Personal", 2),
            CreateCategory("Errands", 3),
            CreateCategory("Learning", 4)
        };

        await _context.Categories.InsertManyAsync(categories, cancellationToken: cancellationToken);
        _logger.LogInformation("Seeded {Count} task categories.", categories.Count);
    }

    private async Task EnsureTasksAsync(CancellationToken cancellationToken)
    {
        var existingCount = await _context.Tasks.CountDocumentsAsync(Builders<TaskItem>.Filter.Empty, cancellationToken: cancellationToken);
        if (existingCount > 0)
        {
            return;
        }

        var categories = await _context.Categories.Find(Builders<TaskCategory>.Filter.Empty).ToListAsync(cancellationToken);
        var categoryByName = categories.ToDictionary(c => c.Name, c => c.Id);

        var now = DateTime.UtcNow;

        var tasks = new List<TaskItem>
        {
            CreateTask("Prepare sprint planning deck", "Summarize accomplishments and upcoming work", now.AddDays(2), TaskPriority.High, new[]{"planning","work"}, categoryByName.GetValueOrDefault("Work")),
            CreateTask("Grocery shopping", "Pick up ingredients for dinner", now.AddDays(1), TaskPriority.Medium, new[]{"food","errands"}, categoryByName.GetValueOrDefault("Errands")),
            CreateTask("Online course: Angular signals", "Complete module on state management", now.AddDays(5), TaskPriority.Medium, new[]{"learning","angular"}, categoryByName.GetValueOrDefault("Learning")),
            CreateTask("Call plumber", "Fix leaking kitchen faucet", now.AddDays(3), TaskPriority.High, new[]{"home","maintenance"}, categoryByName.GetValueOrDefault("Personal")),
            CreateTask("Morning workout", "30 minute strength session", now.Date.AddDays(1), TaskPriority.Low, new[]{"health"}, categoryByName.GetValueOrDefault("Personal"))
        };

        await _context.Tasks.InsertManyAsync(tasks, cancellationToken: cancellationToken);
        _logger.LogInformation("Seeded {Count} task items.", tasks.Count);
    }

    private static TaskCategory CreateCategory(string name, int order)
    {
        return new TaskCategory
        {
            Id = ObjectId.GenerateNewId().ToString(),
            Name = name,
            Order = order
        };
    }

    private static TaskItem CreateTask(string title, string description, DateTime? dueDate, TaskPriority priority, IEnumerable<string> tags, string? categoryId)
    {
        var now = DateTime.UtcNow;
        return new TaskItem
        {
            Id = ObjectId.GenerateNewId().ToString(),
            Title = title,
            Description = description,
            DueDate = dueDate,
            Priority = priority,
            Tags = tags.Select(t => t.Trim()).Distinct(StringComparer.OrdinalIgnoreCase).ToList(),
            TaskCategoryId = categoryId,
            IsCompleted = false,
            CreatedAt = now,
            UpdatedAt = now
        };
    }
}