using FluentValidation;
using TaskManagment.DTO;
using TaskManagment.Repositories;
namespace TaskManagment.FluentValidation
{
    public class UpdateTaskStatusDtoValidation : AbstractValidator<UpdateTaskStatusDto>
    {
        private readonly ITaskRepositoryQuery _taskRepository;

        public UpdateTaskStatusDtoValidation(ITaskRepositoryQuery taskRepository)
        {
            _taskRepository = taskRepository;

            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Task ID is required")
                .MustAsync(async (id, cancellation) => await _taskRepository.Exist(id))
                .WithMessage("Task does not exist");

            RuleFor(x => x.Success)
                .NotEmpty().WithMessage("Statuse is required");
        }
    }
}
