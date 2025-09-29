using AutoMapper;
using ToDoApi.DTOs;
using ToDoApi.Models;

namespace ToDoApi.Mappings;

public class TaskMappingProfile : Profile
{
    public TaskMappingProfile()
    {
        CreateMap<TaskItem, TaskResponseDto>()
            .ForMember(dest => dest.Category, opt => opt.Ignore());

        CreateMap<TaskCreateDto, TaskItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        CreateMap<TaskUpdateDto, TaskItem>()
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
            .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

        CreateMap<TaskCategory, TaskCategoryDto>();
    }
}