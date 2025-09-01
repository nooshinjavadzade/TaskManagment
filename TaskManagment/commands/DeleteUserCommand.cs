using CSharpFunctionalExtensions;
using MediatR;

public sealed record DeleteUserCommand(int UserId) : IRequest<Result>;
