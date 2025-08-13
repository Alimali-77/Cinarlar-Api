using Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Commands.CreateStok;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetDepoByStoks;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetDepoMalzemeById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetStokByMalzemeAndDepo;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class StoksController : ControllerBase
    {
        private readonly IMediator _mediator;
        public StoksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("{DepoId}/depo/{MalzemeId}/malzeme/miktar")]
        public async Task<IActionResult> GetStokMiktarById([FromRoute] GetStokByMalzemeAndDepoQueryRequest getStokByMalzemeAndDepoQueryRequest)
        {
            ListResponse<GetStokByMalzemeAndDepoQueryResponse> response = await _mediator.Send(getStokByMalzemeAndDepoQueryRequest);
            return Ok(response);
        }


        [HttpGet("{DepoId}/depo/{MalzemeId}/malzeme")]
        public async Task<IActionResult> GetStokById([FromRoute] GetDepoMalzemeByIdRequest getDepoMalzemeByIdRequest)
        {
            ListResponse<GetDepoMalzemeByIdResponse> response = await _mediator.Send(getDepoMalzemeByIdRequest);
            return Ok(response);
        }

        [HttpGet("{DepoId}/depo")]
        public async Task<IActionResult> Gets([FromRoute] int DepoId, [FromQuery] GetDepoByStoksQueryRequest getDepoByStoksQueryRequest)
        {
            getDepoByStoksQueryRequest.DepoId = DepoId;
            PagedResponse<GetDepoByStoksQueryResponse> response = await _mediator.Send(getDepoByStoksQueryRequest);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateStokCommandRequest createStokCommandRequest)
        {
            SingleResponse<CreateStokCommandResponse> response = await _mediator.Send(createStokCommandRequest);
            return Ok(response);
        }
    }
}
