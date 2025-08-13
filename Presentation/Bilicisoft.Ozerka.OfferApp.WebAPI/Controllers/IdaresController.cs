using Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Commands.CreateIdare;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Commands.UpdateIdare;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdareById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdareFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdaresDropdown;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class IdaresController : ControllerBase
    {
        private readonly IMediator _mediator;
        public IdaresController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<IActionResult> GetFilters([FromQuery] GetIdareFilterQueryRequest getIdareFilterQueryRequest)
        {
            PagedResponse<GetIdareFilterQueryResponse> response = await _mediator.Send(getIdareFilterQueryRequest);
            return Ok(response);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById([FromRoute] GetIdareByIdQueryRequest getIdareByIdQueryRequest)
        {
            SingleResponse<GetIdareByIdQueryResponse> response = await _mediator.Send(getIdareByIdQueryRequest);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateIdareCommandRequest createIdareCommandRequest)
        {
            SingleResponse<CreateIdareCommandResponse> response = await _mediator.Send(createIdareCommandRequest);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateIdareCommandRequest updateIdareCommandRequest)
        {
            SingleResponse<UpdateIdareCommandResponse> response = await _mediator.Send(updateIdareCommandRequest);
            return Ok(response);
        }

        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown([FromQuery] GetIdaresDropdownQueryRequest getIdaresDropdownQueryRequest)
        {
            ListResponse<GetIdaresDropdownQueryResponse> response = await _mediator.Send(getIdaresDropdownQueryRequest);
            return Ok(response);
        }
    }
}
