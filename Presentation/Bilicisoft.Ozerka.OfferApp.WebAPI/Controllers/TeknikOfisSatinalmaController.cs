using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeknikOfisSatinalma.Commands.CreateTalepFromPozMetraj;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeknikOfisSatinalma.Commands.UpdatePozMetrajPricesFromTeklif;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeknikOfisSatinalma.Queries.GetPozMetrajTaleps;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class TeknikOfisSatinalmaController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TeknikOfisSatinalmaController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("pozMetrajTaleps/{talepId}")]
        public async Task<IActionResult> GetPozMetrajTaleps(long talepId)
        {
            var request = new GetPozMetrajTalepsQueryRequest { TalepId = talepId };
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPost("create-talep")]
        public async Task<IActionResult> CreateTalepFromPozMetraj([FromBody] CreateTalepFromPozMetrajCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPost("update-prices")]
        public async Task<IActionResult> UpdatePozMetrajPricesFromTeklif([FromBody] UpdatePozMetrajPricesFromTeklifCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }
    }
}