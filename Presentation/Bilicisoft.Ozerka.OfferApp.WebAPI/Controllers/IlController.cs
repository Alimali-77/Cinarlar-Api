using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.CreateIl;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.UpdateIl;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.DeleteIl;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Queries.GetIlFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Queries.GetIlsDropdown;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IlController : ControllerBase
    {
        private readonly IMediator _mediator;

        public IlController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("filter")]
        public async Task<IActionResult> GetFilter([FromBody] GetIlFilterQueryRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var request = new GetIlsDropdownQueryRequest();
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateIlCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateIlCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var request = new DeleteIlCommandRequest { Id = id };
            var response = await _mediator.Send(request);
            return Ok(response);
        }
    }
}