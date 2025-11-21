using Application.Features.CallPickups.Queries;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace PMSApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class CallPickupController : ControllerBase
    {
        private readonly IMediator _mediator;
        public CallPickupController(IMediator mediator)
        {
            _mediator = mediator;
        }


        [HttpGet]
        public async Task<IActionResult> GetCallPickups(CancellationToken cancellationToken)
        {
            var result = await _mediator.Send(new GetCallPickupListQuery(), cancellationToken);
            return Ok(result);
        }   
    }
}
