using MongoDB.Bson;
using MongoDB.Driver;
using ToDoApi.Data;
using ToDoApi.Models;

namespace ToDoApi.Repositories;

public class TaskRepository : ITaskRepository
{
    private readonly IMongoCollection<TaskItem> _collection;

    public TaskRepository(IMongoDbContext context)
    {
        _collection = context.Tasks;
    }

    public async Task<(IReadOnlyCollection<TaskItem> Items, long TotalCount)> SearchAsync(TaskQueryOptions options, CancellationToken cancellationToken = default)
    {
        var filter = BuildFilter(options);
        var sort = BuildSortDefinition(options);

        var skip = Math.Max(0, (options.Page - 1) * options.PageSize);
        var limit = Math.Clamp(options.PageSize, 1, 500);

        var itemsTask = _collection
            .Find(filter)
            .Sort(sort)
            .Skip(skip)
            .Limit(limit)
            .ToListAsync(cancellationToken);

        var countTask = _collection.CountDocumentsAsync(filter, cancellationToken: cancellationToken);

        await Task.WhenAll(itemsTask, countTask);

        return (itemsTask.Result, countTask.Result);
    }

    public async Task<TaskItem?> GetByIdAsync(string id, CancellationToken cancellationToken = default)
    {
        return await _collection.Find(x => x.Id == id).FirstOrDefaultAsync(cancellationToken);
    }

    public async Task CreateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        await _collection.InsertOneAsync(task, cancellationToken: cancellationToken);
    }

    public async Task<bool> UpdateAsync(TaskItem task, CancellationToken cancellationToken = default)
    {
        task.UpdatedAt = DateTime.UtcNow;
        var result = await _collection.ReplaceOneAsync(x => x.Id == task.Id, task, cancellationToken: cancellationToken);
        return result.ModifiedCount > 0;
    }

    public async Task<bool> DeleteAsync(string id, CancellationToken cancellationToken = default)
    {
        var result = await _collection.DeleteOneAsync(x => x.Id == id, cancellationToken);
        return result.DeletedCount > 0;
    }

    private static FilterDefinition<TaskItem> BuildFilter(TaskQueryOptions options)
    {
        var builder = Builders<TaskItem>.Filter;
        var filters = new List<FilterDefinition<TaskItem>>();

        if (options.IsCompleted.HasValue)
        {
            filters.Add(builder.Eq(x => x.IsCompleted, options.IsCompleted.Value));
        }

        if (options.Priority.HasValue)
        {
            filters.Add(builder.Eq(x => x.Priority, options.Priority.Value));
        }

        if (!string.IsNullOrWhiteSpace(options.TaskCategoryId))
        {
            filters.Add(builder.Eq(x => x.TaskCategoryId, options.TaskCategoryId));
        }

    if (options.Tags is { Count: > 0 })
        {
            filters.Add(builder.All(x => x.Tags, options.Tags));
        }

        if (options.DueBefore.HasValue)
        {
            filters.Add(builder.Lte(x => x.DueDate, options.DueBefore.Value));
        }

        if (options.DueAfter.HasValue)
        {
            filters.Add(builder.Gte(x => x.DueDate, options.DueAfter.Value));
        }

        if (!string.IsNullOrWhiteSpace(options.Search))
        {
            var regex = new BsonRegularExpression(options.Search, "i");
            var textFilter = builder.Or(
                builder.Regex(x => x.Title, regex),
                builder.Regex(x => x.Description, regex)
            );
            filters.Add(textFilter);
        }

        return filters.Count switch
        {
            0 => builder.Empty,
            1 => filters[0],
            _ => builder.And(filters)
        };
    }

    private static SortDefinition<TaskItem> BuildSortDefinition(TaskQueryOptions options)
    {
        var builder = Builders<TaskItem>.Sort;
        return builder.Ascending(x => x.IsCompleted)
            .Ascending(x => x.DueDate)
            .Ascending(x => x.Priority)
            .Ascending(x => x.Title);
    }
}