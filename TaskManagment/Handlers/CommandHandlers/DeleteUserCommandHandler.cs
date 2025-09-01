using CSharpFunctionalExtensions;
using MediatR;
using TaskManagment.Services;

namespace TaskManagment.Handlers.CommandHandlers
{
    public class DeleteUserCommandHandler : IRequestHandler<DeleteUserCommand, Result>
    {
        private readonly IUserServiceCommand _service;

        public DeleteUserCommandHandler(IUserServiceCommand service)
        {
            _service = service;
        }

        public async Task<Result> Handle(DeleteUserCommand request, CancellationToken cancellationToken)
        {
            return await _service.Remove(request.UserId);
        }
    }
}
