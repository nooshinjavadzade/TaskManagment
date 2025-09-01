using CSharpFunctionalExtensions;
using MediatR;
using TaskManagment.Services;

namespace TaskManagment.Handlers.CommandHandlers
{
    public class CreateUserCommandHandler : IRequestHandler<CreateUserCommand, Result>
    {
        private readonly IUserServiceCommand _service;

        public CreateUserCommandHandler(IUserServiceCommand service)
        {
            _service = service;
        }

        public async Task<Result> Handle(CreateUserCommand request, CancellationToken cancellationToken)
        {
            return await _service.Add(request.Name, request.Age);
        }
    }
}
