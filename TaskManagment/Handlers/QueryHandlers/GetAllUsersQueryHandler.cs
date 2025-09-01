using CSharpFunctionalExtensions;
using MediatR;
using TaskManagment.DTO;
using TaskManagment.Services;

public class GetAllUsersQueryHandler : IRequestHandler<GetAllUsersQuery, Result<IEnumerable<ReadUserDto>>>
{
    private readonly IUserServiceQuery _service;

    public GetAllUsersQueryHandler(IUserServiceQuery service)
    {
        _service = service;
    }

    public async Task<Result<IEnumerable<ReadUserDto>>> Handle(GetAllUsersQuery request, CancellationToken cancellationToken)
    {
        return await _service.GetAll();
    }
}
