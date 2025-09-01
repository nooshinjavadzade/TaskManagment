using CSharpFunctionalExtensions;
using MediatR;
using TaskManagment.DTO;

public sealed record GetAllTasksQuery() : IRequest<Result<IEnumerable<ReadTaskDto>>>;

