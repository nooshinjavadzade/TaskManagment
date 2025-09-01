using CSharpFunctionalExtensions;
using MediatR;
public sealed record UpdateUserNameCommand(int UserId, string NewName): IRequest<Result>;

