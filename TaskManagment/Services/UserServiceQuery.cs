using CSharpFunctionalExtensions;
using Mapster;
using MapsterMapper;
using TaskManagment.DTO;
using TaskManagment.Repositories;

namespace TaskManagment.Services
{
    public class UserServiceQuery : IUserServiceQuery
    {
        private readonly IUserRepositoryQuery _userRepository;
        private readonly IMapper _mapper;

        public UserServiceQuery(IUserRepositoryQuery userRepository, IMapper mapper)
        {
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<Result<IEnumerable<ReadUserDto>>> GetAll()
        {
            var users = await _userRepository.GetAll();
            var dto = _mapper.Map<IEnumerable<ReadUserDto>>(users);
            return Result.Success(dto);
        }
    }
}
