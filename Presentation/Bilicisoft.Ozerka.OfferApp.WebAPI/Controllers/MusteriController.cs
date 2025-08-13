using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Commands.CreateMusteri;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Commands.UpdateMusteri;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Queries.GetMusteriById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Queries.GetMusteriFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Queries.GetMusterisDropdown;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MusteriController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MusteriController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("filter")]
        public async Task<IActionResult> GetFilter([FromBody] GetMusteriFilterQueryRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            var request = new GetMusteriByIdQueryRequest { Id = id };
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpGet("dropdown")]
        public async Task<IActionResult> GetDropdown()
        {
            var request = new GetMusterisDropdownQueryRequest();
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMusteriCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateMusteriCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }
    }
}