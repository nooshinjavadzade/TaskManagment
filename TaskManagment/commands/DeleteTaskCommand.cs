using CSharpFunctionalExtensions;
using MediatR;

public sealed record DeleteTaskCommand(int TaskId) : IRequest<Result>;
