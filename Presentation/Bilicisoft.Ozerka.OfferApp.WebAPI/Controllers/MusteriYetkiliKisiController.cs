using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Commands.CreateMusteriYetkiliKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Commands.UpdateMusteriYetkiliKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Commands.DeleteMusteriYetkiliKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.MusteriYetkiliKisis.Queries.GetMusteriYetkiliKisisByMusteriId;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MusteriYetkiliKisiController : ControllerBase
    {
        private readonly IMediator _mediator;

        public MusteriYetkiliKisiController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("byMusteri/{musteriId}")]
        public async Task<IActionResult> GetByMusteriId(long musteriId)
        {
            var request = new GetMusteriYetkiliKisisByMusteriIdQueryRequest { MusteriId = musteriId };
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMusteriYetkiliKisiCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateMusteriYetkiliKisiCommandRequest request)
        {
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            var request = new DeleteMusteriYetkiliKisiCommandRequest { Id = id };
            var response = await _mediator.Send(request);
            return Ok(response);
        }
    }
}