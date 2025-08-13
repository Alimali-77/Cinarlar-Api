using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepGiders.Commands.CreateOrUpdateTalepGider;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepGiders.Commands.DeleteTalepGider;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepGiders.Queries.GetTalepGiderFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TalepGidersController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TalepGidersController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> Gets([FromQuery] GetTalepGiderFilterQueryRequest getTalepGiderFilterQueryRequest)
        {
            PagedResponse<GetTalepGiderFilterQueryResponse> response = await _mediator.Send(getTalepGiderFilterQueryRequest);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> CreateOrUpdate([FromBody] CreateOrUpdateTalepGiderCommandRequest createOrUpdateTalepGiderCommandRequest)
        {
            SingleResponse<CreateOrUpdateTalepGiderCommandResponse> response = await _mediator.Send(createOrUpdateTalepGiderCommandRequest);
            return Ok(response);
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete([FromRoute] DeleteTalepGiderCommandRequest deleteTalepGiderCommandRequest)
        {
            SingleResponse<DeleteTalepGiderCommandResponse> response = await _mediator.Send(deleteTalepGiderCommandRequest);
            return Ok(response);
        }
    }
}
