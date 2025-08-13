// File: Bilicisoft.Ozerka.OfferApp.WebAPI/Controllers/SirketsController.cs
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Commands.CreateSirket;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Commands.DeleteSirket;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Commands.UpdateSirket;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Commands.UpdateSirketTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetAllSirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetAssociatedTedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetSirketById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetSirketDropdown;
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
    public class SirketsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public SirketsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // ============== DROPDOWN (existing) ==============
        [HttpGet("dropdown")]
        public async Task<IActionResult> GetsDropdown([FromQuery] GetSirketDropdownQueryRequest request)
        {
            ListResponse<GetSirketDropdownQueryResponse> response = await _mediator.Send(request);
            return Ok(response);
        }

        // ============== PAGED + FILTERED GET ALL ==============
        [HttpGet("all")]
        public async Task<IActionResult> GetAllSirkets([FromQuery] GetAllSirketsQueryRequest request)
        {
            PagedResponse<GetAllSirketsQueryResponse> response = await _mediator.Send(request);
            return StatusCode(response.StatusCode, response);
        }

        // ============== GET BY ID ==============
        [HttpGet("{id:long}")]
        public async Task<IActionResult> GetSirketById([FromRoute] long id)
        {
            var query = new GetSirketByIdQueryRequest { Id = id };
            var response = await _mediator.Send(query);
            return StatusCode(response.StatusCode, response);
        }

        // ============== CREATE ==============
        // Must be multipart/form-data if you are uploading a file
        [HttpPost]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> CreateSirket([FromForm] CreateSirketCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }

        // ============== UPDATE ==============
        [HttpPut]
        [Consumes("multipart/form-data")]
        public async Task<IActionResult> UpdateSirket([FromForm] UpdateSirketCommandRequest request)
        {
            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }

        // ============== DELETE (Soft-Delete, but named "DeleteSirket") ==============
        [HttpDelete("{id:long}")]
        public async Task<IActionResult> DeleteSirket([FromRoute] long id)
        {
            var cmd = new DeleteSirketCommandRequest { Id = id };
            var result = await _mediator.Send(cmd);
            return StatusCode(result.StatusCode, result);
        }

        // ============== GET ASSOCIATED TEDARIKCIS ==============
        [HttpGet("{id:long}/tedarikcis")]
        public async Task<IActionResult> GetAssociatedTedarikcis([FromRoute] long id)
        {
            var request = new GetAssociatedTedarikcisQueryRequest { SirketId = id };
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        // ============== UPDATE SIRKET-TEDARIKCI RELATIONSHIPS ==============
        [HttpPut("{id:long}/tedarikcis")]
        public async Task<IActionResult> UpdateSirketTedarikcis([FromRoute] long id, [FromBody] List<long> tedarikciIds)
        {
            var request = new UpdateSirketTedarikciCommandRequest
            {
                SirketId = id,
                TedarikciIds = tedarikciIds
            };

            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }

        // ============== GET SIRKETS BY TEDARIKCI ==============
        [HttpGet("by-tedarikci/{tedarikciId:long}")]
        public async Task<IActionResult> GetSirketsByTedarikci([FromRoute] long tedarikciId, [FromQuery] GetAllSirketsQueryRequest request)
        {
            request.TedarikciId = tedarikciId;
            PagedResponse<GetAllSirketsQueryResponse> response = await _mediator.Send(request);
            return StatusCode(response.StatusCode, response);
        }
    }
}