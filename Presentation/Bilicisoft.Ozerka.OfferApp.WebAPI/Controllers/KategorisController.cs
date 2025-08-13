using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Commands.CreateKategori;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Commands.DeleteKategori;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Commands.UpdateKategori;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategoriById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategoris;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategorisDropdown;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategorisFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class KategorisController : ControllerBase
    {
        private readonly IMediator _mediator;
        public KategorisController(IMediator mediator)
        {
            _mediator = mediator;
        }

        // GetKategorisFilterQueryRequest
        [HttpGet("filter")]
        public async Task<IActionResult> GetFilters([FromQuery] GetKategorisFilterQueryRequest getKategorisFilterQueryRequest)
        {
            PagedResponse<GetKategorisFilterQueryResponse> response = await _mediator.Send(getKategorisFilterQueryRequest);
            return Ok(response);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> Gets([FromRoute] GetKategoriByIdQueryRequest getKategoriByIdQueryRequest)
        {
            SingleResponse<GetKategoriByIdQueryResponse> response = await _mediator.Send(getKategoriByIdQueryRequest);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> Gets([FromQuery] GetKategorisQueryRequest getKategorisQueryRequest)
        {
            ListResponse<GetKategorisQueryResponse> response = await _mediator.Send(getKategorisQueryRequest);
            return Ok(response);
        }

        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete([FromRoute] DeleteKategoriCommandRequest deleteKategoriCommandRequest)
        {
            SingleResponse<DeleteKategoriCommandResponse> response = await _mediator.Send(deleteKategoriCommandRequest);
            return Ok(response);
        }

        [HttpGet("{UstKategoriId}/alt-kategori")]
        public async Task<IActionResult> GetBottomCategories([FromRoute] GetKategorisDropdownQueryRequest getKategorisDropdownQueryRequest)
        {
            ListResponse<GetKategorisDropdownQueryResponse> response = await _mediator.Send(getKategorisDropdownQueryRequest);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateKategoriCommandRequest createKategoriCommandRequest)
        {
            SingleResponse<CreateKategoriCommandResponse> response = await _mediator.Send(createKategoriCommandRequest);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateKategoriCommandRequest updateKategoriCommandRequest)
        {
            SingleResponse<UpdateKategoriCommandResponse> response = await _mediator.Send(updateKategoriCommandRequest);
            return Ok(response);
        }

    }
}
