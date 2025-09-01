using CSharpFunctionalExtensions;
using MediatR;
public sealed record CreateUserCommand(string Name, int? Age) : IRequest<Result>;
