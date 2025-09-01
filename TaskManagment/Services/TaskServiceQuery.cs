using CSharpFunctionalExtensions;
using MapsterMapper;
using TaskManagment.DTO;
using TaskManagment.Models;
using TaskManagment.Repositories;

namespace TaskManagment.Services
{
    public class TaskServiceQuery : ITaskServiceQuery
    {
        private readonly ITaskRepositoryQuery _taskRepository;
        private readonly IMapper _mapper;
        
        public TaskServiceQuery(ITaskRepositoryQuery taskRepository , IMapper mapper)
        {
            _taskRepository = taskRepository;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<ReadTaskDto>>> GetAll()
        {
            var tasks = await _taskRepository.GetAll();
            var dto =  _mapper.Map<IEnumerable<ReadTaskDto>>(tasks);
            return Result.Success(dto);
        }

    }
}
