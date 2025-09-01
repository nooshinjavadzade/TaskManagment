using CSharpFunctionalExtensions;
using MediatR;
using TaskManagment.DTO;

public sealed record GetAllUsersQuery() : IRequest<Result<IEnumerable<ReadUserDto>>>;

