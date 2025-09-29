using Microsoft.Extensions.Options;
using MongoDB.Driver;
using ToDoApi.Configurations;
using ToDoApi.Models;

namespace ToDoApi.Data;

public interface IMongoDbContext
{
    IMongoCollection<TaskItem> Tasks { get; }
    IMongoCollection<TaskCategory> Categories { get; }
}

public class MongoDbContext : IMongoDbContext
{
    private readonly IMongoDatabase _database;
    private readonly MongoSettings _settings;

    public MongoDbContext(IOptions<MongoSettings> options)
    {
        _settings = options.Value;
        var client = new MongoClient(_settings.ConnectionString);
        _database = client.GetDatabase(_settings.DatabaseName);
    }

    public IMongoCollection<TaskItem> Tasks =>
        _database.GetCollection<TaskItem>(_settings.TasksCollectionName);

    public IMongoCollection<TaskCategory> Categories =>
        _database.GetCollection<TaskCategory>(_settings.CategoriesCollectionName);
}