using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagment.DTO;
using Mapster;

namespace TaskManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TaskControllerCommand : ControllerBase
    {
        private readonly IMediator _mediator;

        public TaskControllerCommand(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Add([FromBody] CreatTaskDto dto)
        {
            var command = new CreateTaskCommand(dto.Title, dto.Description, dto.IsCompleted);
            var result = await _mediator.Send(command);
            return result.IsSuccess ? Ok() : BadRequest(result.Error);
        }

        [HttpPatch("UpdateStatus")]
        public async Task<IActionResult> UpdateStatus([FromBody] UpdateTaskStatusDto dto)
        {
            var command = new UpdateTaskStatusCommand(dto.Id, dto.Success);
            var result = await _mediator.Send(command);
            return result.IsSuccess ? Ok() : BadRequest(result.Error);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var command = new DeleteTaskCommand(id);
            var result = await _mediator.Send(command);
            return result.IsSuccess ? Ok() : BadRequest(result.Error);
        }

        [HttpPatch("GiveToUser")]
        public async Task<IActionResult> AssignTaskToUser([FromBody] GiveTaskDto dto)
        {
            var command = new GiveTaskToUserCommand(dto.TaskId, dto.UserId);
            var result = await _mediator.Send(command);
            return result.IsSuccess ? Ok() : BadRequest(result.Error);
        }
    }
}
