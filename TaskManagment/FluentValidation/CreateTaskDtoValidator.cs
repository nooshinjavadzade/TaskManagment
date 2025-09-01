using FluentValidation;
using TaskManagment.DTO;

namespace TaskManagment.FluentValidation
{
    public class CreateTaskDtoValidator : AbstractValidator<CreatTaskDto>
    {
        public CreateTaskDtoValidator()
        {
            RuleFor(t => t.Title)
                .NotEmpty().WithMessage("Title is required.");

            RuleFor(t => t.IsCompleted)
                .NotEmpty().WithMessage("Task statuse is requerd.");
             
        }
    }
}
