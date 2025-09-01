using CSharpFunctionalExtensions;
using MediatR;
using TaskManagment.DTO;
using TaskManagment.Services;

namespace TaskManagment.Handlers.QueryHandlers
{
    public class GetAllTasksQueryHandler : IRequestHandler<GetAllTasksQuery, Result<IEnumerable<ReadTaskDto>>>
    {
        private readonly ITaskServiceQuery _service;

        public GetAllTasksQueryHandler(ITaskServiceQuery service)
        {
            _service = service;
        }

        public async Task<Result<IEnumerable<ReadTaskDto>>> Handle(GetAllTasksQuery request, CancellationToken cancellationToken)
        {
            return await _service.GetAll();
        }
    }
}
