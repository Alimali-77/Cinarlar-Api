using Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Commands.CreateMalzeme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Commands.UpdateMalzeme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilterByKategori;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilterBySirket;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class MalzemesController : ControllerBase
    {
        private readonly IMediator _mediator;
        public MalzemesController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("kategori")]
        public async Task<IActionResult> GetsFilterByKategori([FromQuery] GetMalzemeFilterByKategoriQueryRequest getMalzemeFilterByKategoriQueryRequest)
        {
            PagedResponse<GetMalzemeFilterByKategoriQueryResponse> response = await _mediator.Send(getMalzemeFilterByKategoriQueryRequest);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> Gets([FromQuery] GetMalzemeFilterQueryRequest getMalzemeFilterQueryRequest)
        {
            PagedResponse<GetMalzemeFilterQueryResponse> response = await _mediator.Send(getMalzemeFilterQueryRequest);
            return Ok(response);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById([FromRoute] GetMalzemeByIdQueryRequest getMalzemeByIdQueryRequest)
        {
            SingleResponse<GetMalzemeByIdQueryResponse> response = await _mediator.Send(getMalzemeByIdQueryRequest);
            return Ok(response);
        }

        // New endpoint for getting materials by company
        [HttpGet("sirket/{SirketId}")]
        public async Task<IActionResult> GetsBySirket([FromRoute] long SirketId, [FromQuery] int Page = 0, [FromQuery] int Size = 10)
        {
            var request = new GetMalzemeFilterBySirketQueryRequest
            {
                SirketId = SirketId,
                Page = Page,
                Size = Size
            };

            PagedResponse<GetMalzemeFilterBySirketQueryResponse> response = await _mediator.Send(request);
            return Ok(response);
        }

        // New endpoint to get materials with or without company association
        [HttpGet("hassirket")]
        public async Task<IActionResult> GetsByHasSirket([FromQuery] bool hasSirket, [FromQuery] int Page = 0, [FromQuery] int Size = 10)
        {
            var request = new GetMalzemeFilterQueryRequest
            {
                HasSirket = hasSirket,
                Page = Page,
                Size = Size
            };

            PagedResponse<GetMalzemeFilterQueryResponse> response = await _mediator.Send(request);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateMalzemeCommandRequest createMalzemeCommandRequest)
        {
            SingleResponse<CreateMalzemeCommandResponse> response = await _mediator.Send(createMalzemeCommandRequest);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateMalzemeCommandRequest updateMalzemeCommandRequest)
        {
            SingleResponse<UpdateMalzemeCommandResponse> response = await _mediator.Send(updateMalzemeCommandRequest);
            return Ok(response);
        }
    }
}