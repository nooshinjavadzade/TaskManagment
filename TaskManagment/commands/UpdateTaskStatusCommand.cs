using CSharpFunctionalExtensions;
using MediatR;

public sealed record UpdateTaskStatusCommand(int TaskId, bool IsCompleted) : IRequest<Result>;
