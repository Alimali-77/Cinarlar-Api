// File: Bilicisoft.Ozerka.OfferApp.WebAPI/Controllers/TedarikcisController.cs
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifDokumans.Queries.GetTalepTeklifDokumansByTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Queries.GetTalepTeklifByTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Commands.CreateTedarikciDokuman;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Commands.UpdateTedarikciDokumans;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Queries.GetTedarikciDokumanByYetkili;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Queries.GetTedarikciDokumanFilters;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKategoris.Commands.CreateOrUpdateTedarikciKategori;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKategoris.Queries.GetTedarikciKategoriByTedarikciId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKisis.Commands.CreateTedarikciKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKisis.Commands.DeleteTedarikciKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKisis.Queries.GetTedarikciKisiFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.CreateTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.DeleteTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.UpdateTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Commands.UpdateTedarikciSirket;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetAssociatedSirkets;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciByKategori;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciDetailById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciSubes.Commands.CreateTedarikciSube;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciSubes.Commands.DeleteTedarikciSube;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciSubes.Queries.GetTedarikciSubeFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TedarikcisController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TedarikcisController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("{TedarikciId}/nots")]
        public async Task<IActionResult> CreateTedarikciDokuman([FromRoute] long TedarikciId, [FromQuery, FromForm] CreateTedarikciDokumanCommandRequest createTedarikciDokumanCommandRequest)
        {
            createTedarikciDokumanCommandRequest.TedarikciId = TedarikciId;
            SingleResponse<CreateTedarikciDokumanCommandResponse> response = await _mediator.Send(createTedarikciDokumanCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("{TedarikciId}/nots")]
        public async Task<IActionResult> CreateTedarikciDokuman([FromRoute] long TedarikciId, [FromQuery] GetTedarikciDokumanFiltersQueryRequest getTedarikciDokumanFiltersQueryRequest)
        {
            getTedarikciDokumanFiltersQueryRequest.TedarikciId = TedarikciId;
            PagedResponse<GetTedarikciDokumanFiltersQueryResponse> response = await _mediator.Send(getTedarikciDokumanFiltersQueryRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpDelete("{Id}")]
        public async Task<IActionResult> DeleteTedarikci([FromRoute] DeleteTedarikciCommandRequest deleteTedarikciCommandRequest)
        {
            SingleResponse<DeleteTedarikciCommandResponse> response = await _mediator.Send(deleteTedarikciCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPut("{TedarikciId}/nots")]
        public async Task<IActionResult> UpdateTedarikciDokuman([FromRoute] long TedarikciId, [FromBody] UpdateTedarikciDokumansCommandRequest updateTedarikciDokumansCommandRequest)
        {
            SingleResponse<UpdateTedarikciDokumansCommandResponse> response = await _mediator.Send(updateTedarikciDokumansCommandRequest);
            return Ok(response);
        }

        [HttpGet("{TedarikciId}/nots-yetki")]
        public async Task<IActionResult> GetTedarikciDokumanByYetkili([FromRoute] long TedarikciId, [FromQuery] GetTedarikciDokumanByYetkiliQueryRequest getTedarikciDokumanByYetkiliQueryRequest)
        {
            ListResponse<GetTedarikciDokumanByYetkiliQueryResponse> response = await _mediator.Send(getTedarikciDokumanByYetkiliQueryRequest);
            return Ok(response);
        }

        [HttpGet("{TedarikciId}/dokumans")]
        public async Task<IActionResult> GetTedarikciTalepTeklifDokumans([FromRoute] long TedarikciId, [FromQuery] GetTalepTeklifDokumansByTedarikciQueryRequest getTalepTeklifDokumansByTedarikciQueryRequest)
        {
            getTalepTeklifDokumansByTedarikciQueryRequest.TedarikciId = TedarikciId;
            PagedResponse<GetTalepTeklifDokumansByTedarikciQueryResponse> response = await _mediator.Send(getTalepTeklifDokumansByTedarikciQueryRequest);
            return Ok(response);
        }

        [HttpGet("{TedarikciId}/talep-teklif")]
        public async Task<IActionResult> GetTedarikciTalepTeklif([FromRoute] GetTalepTeklifByTedarikciQueryRequest getTalepTeklifByTedarikciQueryRequest)
        {
            ListResponse<GetTalepTeklifByTedarikciQueryResponse> response = await _mediator.Send(getTalepTeklifByTedarikciQueryRequest);
            return Ok(response);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById([FromRoute] GetTedarikciByIdQueryRequest getTedarikciByIdQueryRequest)
        {
            SingleResponse<GetTedarikciByIdQueryResponse> response = await _mediator.Send(getTedarikciByIdQueryRequest);
            return Ok(response);
        }

        [HttpPost("search")]
        public async Task<IActionResult> Gets([FromBody] GetTedarikciFilterQueryRequest getTedarikciFilterQueryRequest)
        {
            PagedResponse<GetTedarikciFilterQueryResponse> response = await _mediator.Send(getTedarikciFilterQueryRequest);
            return Ok(response);
        }

        [HttpGet("kategori")]
        public async Task<IActionResult> GetKategoriFilters([FromQuery] GetTedarikciByKategoriQueryRequest getTedarikciByKategoriQueryRequest)
        {
            PagedResponse<GetTedarikciByKategoriQueryResponse> response = await _mediator.Send(getTedarikciByKategoriQueryRequest);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTedarikciCommandRequest createTedarikciCommandRequest)
        {
            SingleResponse<CreateTedarikciCommandResponse> response = await _mediator.Send(createTedarikciCommandRequest);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateTedarikciCommandRequest updateTedarikciCommandRequest)
        {
            SingleResponse<UpdateTedarikciCommandResponse> response = await _mediator.Send(updateTedarikciCommandRequest);
            return Ok(response);
        }

        [HttpGet("{TedarikciId}/detay")]
        public async Task<IActionResult> GetDetail([FromQuery] GetTedarikciDetailByIdQueryRequest getTedarikciDetailByIdQueryRequest, [FromRoute] long TedarikciId)
        {
            getTedarikciDetailByIdQueryRequest.TedarikciId = TedarikciId;
            SingleResponse<GetTedarikciDetailByIdQueryResponse> response = await _mediator.Send(getTedarikciDetailByIdQueryRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpDelete("{TedarikciId}/kisi/{Id}")]
        public async Task<IActionResult> DeleteKisis([FromRoute] DeleteTedarikciKisiCommandRequest deleteTedarikciKisiCommandRequest)
        {
            SingleResponse<DeleteTedarikciKisiCommandResponse> response = await _mediator.Send(deleteTedarikciKisiCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpDelete("{TedarikciId}/sube/{Id}")]
        public async Task<IActionResult> DeleteSubes([FromRoute] DeleteTedarikciSubeCommandRequest deleteTedarikciSubeCommandRequest)
        {
            SingleResponse<DeleteTedarikciSubeCommandResponse> response = await _mediator.Send(deleteTedarikciSubeCommandRequest);
            return Ok(response);
        }

        [HttpGet("{TedarikciId}/sube")]
        public async Task<IActionResult> GetSubes([FromQuery] GetTedarikciSubeFilterQueryRequest getTedarikciSubeFilterQueryRequest, [FromRoute] long TedarikciId)
        {
            getTedarikciSubeFilterQueryRequest.TedarikciId = TedarikciId;
            PagedResponse<GetTedarikciSubeFilterQueryResponse> response = await _mediator.Send(getTedarikciSubeFilterQueryRequest);
            return Ok(response);
        }

        [HttpPost("{TedarikciId}/sube")]
        public async Task<IActionResult> CreateSubes([FromBody] CreateTedarikciSubeCommandRequest createTedarikciSubeCommandRequest, [FromRoute] long TedarikciId)
        {
            createTedarikciSubeCommandRequest.TedarikciId = TedarikciId;
            SingleResponse<CreateTedarikciSubeCommandResponse> response = await _mediator.Send(createTedarikciSubeCommandRequest);
            return Ok(response);
        }

        [HttpGet("{TedarikciId}/kisi")]
        public async Task<IActionResult> GetKisis([FromQuery] GetTedarikciKisiFilterQueryRequest getTedarikciKisiFilterQueryRequest, [FromRoute] long TedarikciId)
        {
            getTedarikciKisiFilterQueryRequest.TedarikciId = TedarikciId;
            PagedResponse<GetTedarikciKisiFilterQueryResponse> response = await _mediator.Send(getTedarikciKisiFilterQueryRequest);
            return Ok(response);
        }

        [HttpPost("{TedarikciId}/kisi")]
        public async Task<IActionResult> CreateKisis([FromBody] CreateTedarikciKisiCommandRequest createTedarikciKisiCommandRequest, [FromRoute] long TedarikciId)
        {
            createTedarikciKisiCommandRequest.TedarikciId = TedarikciId;
            SingleResponse<CreateTedarikciKisiCommandResponse> response = await _mediator.Send(createTedarikciKisiCommandRequest);
            return Ok(response);
        }

        [HttpGet("{TedarikciId}/kategori")]
        public async Task<IActionResult> GetKategoris([FromQuery] GetTedarikciKategoriByTedarikciIdQueryRequest getTedarikciKategoriByTedarikciIdQueryRequest, [FromRoute] long TedarikciId)
        {
            getTedarikciKategoriByTedarikciIdQueryRequest.TedarikciId = TedarikciId;
            SingleResponse<GetTedarikciKategoriByTedarikciIdQueryResponse> response = await _mediator.Send(getTedarikciKategoriByTedarikciIdQueryRequest);
            return Ok(response);
        }

        [HttpPost("{TedarikciId}/kategori")]
        public async Task<IActionResult> CreateOrUpdateKategoris([FromBody] CreateOrUpdateTedarikciKategoriCommandRequest createOrUpdateTedarikciKategoriCommandRequest, [FromRoute] long TedarikciId)
        {
            createOrUpdateTedarikciKategoriCommandRequest.TedarikciId = TedarikciId;
            SingleResponse<CreateOrUpdateTedarikciKategoriCommandResponse> response = await _mediator.Send(createOrUpdateTedarikciKategoriCommandRequest);
            return Ok(response);
        }

        // ============== NEW ENDPOINTS FOR SIRKET RELATIONSHIPS ==============

        // Get all associated Sirkets for a Tedarikci
        [HttpGet("{TedarikciId}/sirkets")]
        public async Task<IActionResult> GetAssociatedSirkets([FromRoute] long TedarikciId)
        {
            var request = new GetAssociatedSirketsQueryRequest { TedarikciId = TedarikciId };
            var response = await _mediator.Send(request);
            return Ok(response);
        }

        // Update Tedarikci-Sirket relationships
        [HttpPut("{TedarikciId}/sirkets")]
        public async Task<IActionResult> UpdateTedarikciSirkets([FromRoute] long TedarikciId, [FromBody] List<long> sirketIds)
        {
            var request = new UpdateTedarikciSirketCommandRequest
            {
                TedarikciId = TedarikciId,
                SirketIds = sirketIds
            };

            var result = await _mediator.Send(request);
            return StatusCode(result.StatusCode, result);
        }

        // Get Tedarikcis filtered by SirketId
        [HttpGet("by-sirket/{SirketId:long}")]
        public async Task<IActionResult> GetTedarikcisBySirket([FromRoute] long SirketId, [FromQuery] int Page = 0, [FromQuery] int Size = 10)
        {
            var request = new GetTedarikciFilterQueryRequest
            {
                SirketId = SirketId,
                Page = Page,
                Size = Size
            };

            PagedResponse<GetTedarikciFilterQueryResponse> response = await _mediator.Send(request);
            return Ok(response);
        }
    }
}