using MongoDB.Driver;
using ToDoApi.Data;
using ToDoApi.Models;

namespace ToDoApi.Repositories;

public class TaskCategoryRepository : ITaskCategoryRepository
{
    private readonly IMongoCollection<TaskCategory> _collection;

    public TaskCategoryRepository(IMongoDbContext context)
    {
        _collection = context.Categories;
    }

    public async Task<IReadOnlyCollection<TaskCategory>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var cursor = await _collection
            .Find(Builders<TaskCategory>.Filter.Empty)
            .SortBy(x => x.Order)
            .ThenBy(x => x.Name)
            .ToListAsync(cancellationToken);

        return cursor;
    }

    public async Task<Dictionary<string, TaskCategory>> GetByIdsAsync(IEnumerable<string> ids, CancellationToken cancellationToken = default)
    {
        var idList = ids.Where(id => !string.IsNullOrWhiteSpace(id)).Distinct().ToList();
        if (idList.Count == 0)
        {
            return new Dictionary<string, TaskCategory>();
        }

        var filter = Builders<TaskCategory>.Filter.In(x => x.Id, idList);
        var categories = await _collection.Find(filter).ToListAsync(cancellationToken);
        return categories.ToDictionary(x => x.Id);
    }
}