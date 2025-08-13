using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Commands.CreatePozKitabi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Commands.UpdatePozKitabi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Queries.GetPozKitabis;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PozKitabiController : ControllerBase
    {
        private readonly IMediator _mediator;

        public PozKitabiController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var request = new GetPozKitabisQueryRequest();
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePozKitabiCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdatePozKitabiCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }
    }
}