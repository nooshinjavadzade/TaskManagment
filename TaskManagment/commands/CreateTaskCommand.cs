using CSharpFunctionalExtensions;
using MediatR;

public sealed record CreateTaskCommand(string Title, string Description, bool IsCompleted): IRequest<Result>;

