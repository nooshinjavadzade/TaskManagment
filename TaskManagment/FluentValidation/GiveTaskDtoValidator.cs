using FluentValidation;
using TaskManagment.DTO;
using TaskManagment.Repositories;

namespace TaskManagment.FluentValidation
{
    public class GiveTaskDtoValidator : AbstractValidator<GiveTaskDto>
    {
        private readonly IUserRepositoryQuery _userRepository;
        private readonly ITaskRepositoryQuery _taskRepository;
        public GiveTaskDtoValidator(IUserRepositoryQuery userRepository , ITaskRepositoryQuery taskRepository)
        {
            _userRepository = userRepository;
            _taskRepository = taskRepository;

            RuleFor(x => x.UserId)
                .GreaterThan(0).WithMessage("UserId must be a positive integer")
                .NotEmpty().WithMessage("User ID is required")
                .MustAsync(async (id, cancellation) => await _userRepository.Exist(id))
                .WithMessage("User does not exist");

            RuleFor(x => x.TaskId)
                .GreaterThan(0).WithMessage("TaskId must be a positive integer")
                .NotEmpty().WithMessage("Task ID is required")
                .MustAsync(async (id, cancellation) => await _userRepository.Exist(id))
                .WithMessage("Task does not exist");
        }
    }
}
