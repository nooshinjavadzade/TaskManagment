using MediatR;

namespace TaskManagment.Handlers.EventHandler
{
    public class TaskCreatedEventHandler : INotificationHandler<TaskCreatedEvent>
    {
        private readonly ITaskServiceQuery _queryService;

        public TaskCreatedEventHandler(ITaskServiceQuery queryService)
        {
            _queryService = queryService;
        }

        public async Task Handle(TaskCreatedEvent @event, CancellationToken cancellationToken)
        {
            await _queryService.AddToQueryDatabase(new TaskDto
            {
                Title = @event.Title,
                Description = @event.Description,
                IsCompleted = @event.IsCompleted
            });
        }
    }
}
