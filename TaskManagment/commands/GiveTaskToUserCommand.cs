using CSharpFunctionalExtensions;
using MediatR;

public sealed record GiveTaskToUserCommand(int TaskId, int UserId) : IRequest<Result>;

