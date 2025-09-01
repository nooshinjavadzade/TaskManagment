using FluentValidation;
using TaskManagment.DTO;
using TaskManagment.Repositories;

namespace TaskManagment.FluentValidation
{
    public class UpdateUserNameDtoValidator  : AbstractValidator<UpdateUserNameDto>
    {
        private readonly IUserRepositoryQuery _userRepository;

        public UpdateUserNameDtoValidator(IUserRepositoryQuery userRepository)
        {
            _userRepository = userRepository;

            RuleFor(x => x.UserName)
                .NotEmpty().WithMessage("Name is required");

            RuleFor(x => x.Id) 
                .NotEmpty().WithMessage("User ID is required")
                .MustAsync(async (id, cancellation) => await _userRepository.Exist(id))
                .WithMessage("User does not exist");
        }
    }
}
