using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.DeleteTalepMalzeme;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TalepMalzemesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TalepMalzemesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete([FromRoute] DeleteTalepMalzemeCommandRequest deleteTalepMalzemeCommandRequest)
        {
            SingleResponse<DeleteTalepMalzemeCommandResponse> response = await _mediator.Send(deleteTalepMalzemeCommandRequest);
            return Ok(response);
        }
    }
}
