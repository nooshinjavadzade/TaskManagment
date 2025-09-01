using FluentValidation;
using TaskManagment.DTO;

namespace TaskManagment.FluentValidation
{
    public class CreateUserDtoValidator : AbstractValidator<CreatUserDto>
    {
        public CreateUserDtoValidator() {

            RuleFor(user => user.Name)
            .NotEmpty().WithMessage("Name is required.");

            RuleFor(x => x.Age)
                .GreaterThanOrEqualTo(0).When(x => x.Age.HasValue);
        }
    }
}
