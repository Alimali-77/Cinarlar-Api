using Bilicisoft.Ozerka.OfferApp.Application.Features.Auth.Commands;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Dashboards.Queries.GetDashboardByTalep;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DashboardController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("talep")]
        public async Task<IActionResult> DashboardTalep([FromQuery] GetDashboardByTalepQueryRequest getDashboardByTalepQueryRequest)
        {
            SingleResponse<GetDashboardByTalepQueryResponse> respone = await _mediator.Send(getDashboardByTalepQueryRequest);
            return Ok(respone);
        }
    }
}
