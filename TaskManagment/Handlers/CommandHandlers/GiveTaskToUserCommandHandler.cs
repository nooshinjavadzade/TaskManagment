using CSharpFunctionalExtensions;
using MediatR;
using TaskManagment.Services;

namespace TaskManagment.Handlers.CommandHandlers
{
    public class GiveTaskToUserCommandHandler : IRequestHandler<GiveTaskToUserCommand, Result>
    {
        private readonly ITaskServiceCommand _service;

        public GiveTaskToUserCommandHandler(ITaskServiceCommand service)
        {
            _service = service;
        }

        public async Task<Result> Handle(GiveTaskToUserCommand request, CancellationToken cancellationToken)
        {
            return await _service.GiveTaskToUser(request.TaskId, request.UserId);
        }
    }
}
