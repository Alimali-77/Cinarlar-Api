using Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Commands.CreateDepo;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Commands.UpdateDepo;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoBySantiye;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DeposController : ControllerBase
    {
        private readonly IMediator _mediator;
        public DeposController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet]
        public async Task<IActionResult> Gets([FromQuery] GetDepoFilterQueryRequest getDepoFilterQueryRequest)
        {
            PagedResponse<GetDepoFilterQueryResponse> response = await _mediator.Send(getDepoFilterQueryRequest);
            return Ok(response);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById([FromRoute] GetDepoByIdQueryRequest getDepoByIdQueryRequest)
        {
            SingleResponse<GetDepoByIdQueryResponse> response = await _mediator.Send(getDepoByIdQueryRequest);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDepoCommandRequest createDepoCommandRequest)
        {
            SingleResponse<CreateDepoCommandResponse> response = await _mediator.Send(createDepoCommandRequest);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateDepoCommandRequest updateDepoCommandRequest)
        {
            SingleResponse<UpdateDepoCommandResponse> response = await _mediator.Send(updateDepoCommandRequest);
            return Ok(response);
        }

        [HttpGet("{SantiyeId}/santiye")]
        public async Task<IActionResult> GetDeposSantiyes([FromRoute] GetDepoBySantiyeQueryRequest getDepoBySantiyeQueryRequest)
        {
            ListResponse<GetDepoBySantiyeQueryResponse> response = await _mediator.Send(getDepoBySantiyeQueryRequest);
            return Ok(response);
        }
    }
}
