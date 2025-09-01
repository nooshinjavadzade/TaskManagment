using CSharpFunctionalExtensions;
using MediatR;
using TaskManagment.Services;

namespace TaskManagment.Handlers.CommandHandlers
{
    public class DeleteTaskCommandHandler : IRequestHandler<DeleteTaskCommand, Result>
    {
        private readonly ITaskServiceCommand _service;

        public DeleteTaskCommandHandler(ITaskServiceCommand service)
        {
            _service = service;
        }

        public async Task<Result> Handle(DeleteTaskCommand request, CancellationToken cancellationToken)
        {
            return await _service.Remove(request.TaskId);
        }
    }
}
