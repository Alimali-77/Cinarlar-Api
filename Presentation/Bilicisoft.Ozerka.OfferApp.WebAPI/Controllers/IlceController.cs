using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Commands.CreateIlce;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Commands.UpdateIlce;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Commands.DeleteIlce;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Queries.GetIlceFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Queries.GetIlcesBySehirId;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IlceController : ControllerBase
    {
        private readonly IMediator _mediator;

        public IlceController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("filter")]
        public async Task<IActionResult> GetFilter([FromBody] GetIlceFilterQueryRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpGet("bySehir/{sehirId}")]
        public async Task<IActionResult> GetBySehirId(long sehirId)
        {
            var request = new GetIlcesBySehirIdQueryRequest { SehirId = sehirId };
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateIlceCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateIlceCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var request = new DeleteIlceCommandRequest { Id = id };
            var response = await _mediator.Send(request);
            return Ok(response);
        }
    }
}