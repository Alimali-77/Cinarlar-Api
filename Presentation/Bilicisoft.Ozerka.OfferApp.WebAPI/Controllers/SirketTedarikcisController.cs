// File: Bilicisoft.Ozerka.OfferApp.WebAPI/Controllers/SirketTedarikcisController.cs
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.CreateSirketTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.DeleteSirketTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.SetPrimarySirketTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.UpdateBulkSirketTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.UpdateSirketTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikciById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikciFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikcisBySirket;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikcisByTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SirketTedarikcisController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SirketTedarikcisController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ============== CREATE RELATIONSHIP ==============
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSirketTedarikciCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }

        // ============== UPDATE RELATIONSHIP ==============
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateSirketTedarikciCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }

        // ============== DELETE RELATIONSHIP ==============
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> Delete([FromRoute] long id)
        {
            var request = new DeleteSirketTedarikciCommandRequest { Id = id };
            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }

        // ============== GET RELATIONSHIP BY ID ==============
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetById([FromRoute] long id)
        {
            var request = new GetSirketTedarikciByIdQueryRequest { Id = id };
            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }

        // ============== FILTER RELATIONSHIPS ==============
        [HttpGet("filter")]
        public async Task<IActionResult> GetFilter([FromQuery] GetSirketTedarikciFilterQueryRequest request)
        {
            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }

        // ============== GET RELATIONSHIPS BY SIRKET ID ==============
        [HttpGet("by-sirket/{sirketId:long}")]
        public async Task<IActionResult> GetBySirket([FromRoute] long sirketId)
        {
            var request = new GetSirketTedarikcisBySirketQueryRequest { SirketId = sirketId };
            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }

        // ============== GET RELATIONSHIPS BY TEDARIKCI ID ==============
        [HttpGet("by-tedarikci/{tedarikciId:long}")]
        public async Task<IActionResult> GetByTedarikci([FromRoute] long tedarikciId)
        {
            var request = new GetSirketTedarikcisByTedarikciQueryRequest { TedarikciId = tedarikciId };
            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }

        // ============== SET PRIMARY RELATIONSHIP ==============
        [HttpPut("{id:long}/set-primary")]
        public async Task<IActionResult> SetPrimary([FromRoute] long id)
        {
            var request = new SetPrimarySirketTedarikciCommandRequest { Id = id };
            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }

        // ============== UPDATE BULK RELATIONSHIPS ==============
        [HttpPut("bulk-update")]
        public async Task<IActionResult> BulkUpdate([FromBody] UpdateBulkSirketTedarikciCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }
    }
}