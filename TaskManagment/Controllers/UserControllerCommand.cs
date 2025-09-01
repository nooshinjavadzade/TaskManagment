using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagment.DTO;
using TaskManagment.Services;

namespace TaskManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserControllerCommand : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserControllerCommand(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreatUserDto dto)
        {
            var command = new CreateUserCommand(dto.Name, dto.Age);
            var result = await _mediator.Send(command);

            return result.IsSuccess? Ok() : BadRequest(result.Error);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteUserCommand(id);
            var result = await _mediator.Send(command);
            return result.IsSuccess ? Ok() : BadRequest(result.Error);
        }

        [HttpPatch]
        public async Task<IActionResult> UpdateName([FromBody] UpdateUserNameDto dto)
        {
            var command = new UpdateUserNameCommand(dto.Id, dto.NewName);
            var result = await _mediator.Send(command);
            return result.IsSuccess ? Ok() : BadRequest(result.Error);
        }
    }
}
