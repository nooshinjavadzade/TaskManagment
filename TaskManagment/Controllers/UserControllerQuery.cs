using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace TaskManagment.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UserControllerQuery : ControllerBase
    {
        private readonly IMediator _mediator;

        public UserControllerQuery(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _mediator.Send(new GetAllUsersQuery());
            return result.IsSuccess ? Ok(result.Value) : BadRequest(result.Error);
        }
    }
}
