using System.Reflection;
using FluentValidation;
using FluentValidation.AspNetCore;
using Microsoft.Extensions.DependencyInjection;
using ToDoApi.Data;
using ToDoApi.DTOs;
using ToDoApi.Services;
using ToDoApi.Validators;

namespace ToDoApi.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplicationServices(this IServiceCollection services)
    {
        services.AddSingleton<IMongoDbContext, MongoDbContext>();

        services.AddScoped<Repositories.ITaskRepository, Repositories.TaskRepository>();
        services.AddScoped<Repositories.ITaskCategoryRepository, Repositories.TaskCategoryRepository>();

        services.AddScoped<ITaskService, TaskService>();
        services.AddScoped<ITaskCategoryService, TaskCategoryService>();

        services.AddAutoMapper(Assembly.GetExecutingAssembly());

        services.AddFluentValidationAutoValidation();
        services.AddValidatorsFromAssemblyContaining<TaskCreateDtoValidator>();

        services.AddProblemDetails();

        services.ConfigureHttpJsonOptions(options =>
        {
            options.SerializerOptions.Converters.Add(new System.Text.Json.Serialization.JsonStringEnumConverter());
        });

        return services;
    }
}