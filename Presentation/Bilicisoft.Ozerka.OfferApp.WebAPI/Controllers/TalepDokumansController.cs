using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDokumans.Commands.DeleteTalepDokuman;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TalepDokumansController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TalepDokumansController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete([FromRoute] DeleteTalepDokumanCommandRequest deleteTalepDokumanCommandRequest)
        {
            SingleResponse<DeleteTalepDokumanCommandResponse> response = await _mediator.Send(deleteTalepDokumanCommandRequest);
            return Ok(response);
        }
    }
}
