using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Commands.CreateDigerGider;
using Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Commands.UpdateDigerGider;
using Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Commands.DeleteDigerGider;
using Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Queries.GetDigerGidersByYaklasikMaliyetId;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class DigerGiderController : ControllerBase
    {
        private readonly IMediator _mediator;

        public DigerGiderController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("byYaklasikMaliyet")]
        public async Task<IActionResult> GetByYaklasikMaliyetId([FromBody] GetDigerGidersByYaklasikMaliyetIdQueryRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateDigerGiderCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateDigerGiderCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var request = new DeleteDigerGiderCommandRequest { Id = id };
            var response = await _mediator.Send(request);
            return Ok(response);
        }
    }
}