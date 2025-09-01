using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using TaskManagment.DTO;
using TaskManagment.Services;

namespace TaskManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TasksControllerQuery : ControllerBase
    {
        private readonly IMediator _mediator;

        public TasksControllerQuery(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllTasksQuery());
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }

    }
}
