using Bilicisoft.Ozerka.OfferApp.Application.Features.Claims.Queries.GetClaims;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ClaimsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public ClaimsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Gets([FromQuery] GetClaimsQueryRequest getClaimsQueryRequest)
        {
            ListResponse<GetClaimsQueryResponse> response = await _mediator.Send(getClaimsQueryRequest);
            return Ok(response);
        }
    }
}
