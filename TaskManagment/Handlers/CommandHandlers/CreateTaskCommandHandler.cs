using CSharpFunctionalExtensions;
using MediatR;
using TaskManagment.Services;

namespace TaskManagment.Handlers.CommandHandlers
{
    public class CreateTaskCommandHandler : IRequestHandler<CreateTaskCommand, Result>
    {
        private readonly ITaskServiceCommand _service;

        public CreateTaskCommandHandler(ITaskServiceCommand service)
        {
            _service = service;
        }

        public async Task<Result> Handle(CreateTaskCommand request, CancellationToken cancellationToken)
        {
            return await _service.Add(request.Title, request.IsCompleted, request.Description);
        }
    }
}
