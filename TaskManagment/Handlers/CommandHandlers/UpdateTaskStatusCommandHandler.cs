using CSharpFunctionalExtensions;
using MediatR;
using TaskManagment.Services;

namespace TaskManagment.Handlers.CommandHandlers
{
    public class UpdateTaskStatusCommandHandler : IRequestHandler<UpdateTaskStatusCommand, Result>
    {
        private readonly ITaskServiceCommand _service;

        public UpdateTaskStatusCommandHandler(ITaskServiceCommand service)
        {
            _service = service;
        }

        public async Task<Result> Handle(UpdateTaskStatusCommand request, CancellationToken cancellationToken)
        {
            return await _service.UpdateStatuse(request.TaskId, request.IsCompleted);
        }
    }
}
