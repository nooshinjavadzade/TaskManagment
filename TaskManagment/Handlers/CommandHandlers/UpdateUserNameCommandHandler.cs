using CSharpFunctionalExtensions;
using MediatR;
using TaskManagment.Services;

namespace TaskManagment.Handlers.CommandHandlers
{
    public class UpdateUserNameCommandHandler : IRequestHandler<UpdateUserNameCommand, Result>
    {
        private readonly IUserServiceCommand _service;

        public UpdateUserNameCommandHandler(IUserServiceCommand service)
        {
            _service = service;
        }

        public async Task<Result> Handle(UpdateUserNameCommand request, CancellationToken cancellationToken)
        {
            return await _service.UpdateName(request.UserId, request.NewName);
        }
    }
}
