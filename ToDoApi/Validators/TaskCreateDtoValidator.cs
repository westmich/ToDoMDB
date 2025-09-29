using FluentValidation;
using ToDoApi.DTOs;

namespace ToDoApi.Validators;

public class TaskCreateDtoValidator : AbstractValidator<TaskCreateDto>
{
    public TaskCreateDtoValidator()
    {
        RuleFor(x => x.Title)
            .NotEmpty()
            .MaximumLength(200);

        RuleFor(x => x.Description)
            .MaximumLength(2000)
            .When(x => !string.IsNullOrWhiteSpace(x.Description));

        RuleFor(x => x.DueDate)
            .Must(date => !date.HasValue || date.Value.Date >= DateTime.UtcNow.Date)
            .WithMessage("Due date cannot be in the past.");

        RuleForEach(x => x.Tags)
            .NotEmpty()
            .MaximumLength(50);

        RuleFor(x => x.Tags)
            .Must(tags => tags.Distinct(StringComparer.OrdinalIgnoreCase).Count() == tags.Count)
            .WithMessage("Tags must be unique.");

        RuleFor(x => x.TaskCategoryId)
            .Matches("^[a-fA-F0-9]{24}$")
            .When(x => !string.IsNullOrWhiteSpace(x.TaskCategoryId))
            .WithMessage("Category must be a valid ObjectId.");
    }
}