namespace ToDoApi.Configurations;

public class MongoSettings
{
    public const string SectionName = "MongoSettings";

    public string ConnectionString { get; set; } = "mongodb://localhost:27017";

    public string DatabaseName { get; set; } = "ToDoDemo";

    public string TasksCollectionName { get; set; } = "tasks";

    public string CategoriesCollectionName { get; set; } = "categories";
}