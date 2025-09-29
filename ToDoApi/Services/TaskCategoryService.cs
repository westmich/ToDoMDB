using AutoMapper;
using ToDoApi.DTOs;
using ToDoApi.Repositories;

namespace ToDoApi.Services;

public class TaskCategoryService : ITaskCategoryService
{
    private readonly ITaskCategoryRepository _repository;
    private readonly IMapper _mapper;

    public TaskCategoryService(ITaskCategoryRepository repository, IMapper mapper)
    {
        _repository = repository;
        _mapper = mapper;
    }

    public async Task<IReadOnlyCollection<TaskCategoryDto>> GetAllAsync(CancellationToken cancellationToken = default)
    {
        var categories = await _repository.GetAllAsync(cancellationToken);
        return _mapper.Map<IReadOnlyCollection<TaskCategoryDto>>(categories);
    }
}