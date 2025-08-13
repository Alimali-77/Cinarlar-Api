using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDetays.Queries.GetTalepDetayByTalepId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDokumans.Commands.UploadTalepDokuman;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDokumans.Queries.GetTalepDokumanByTalepId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetays.Commands.UpdateRangeTMD;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayYorums.Commands.CreateTalepMalzemeDetayYorum;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayYorums.Queries.GetTalepMalzemeDetayYorumsById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.AssignTalepMalzeme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.CreateTalepMalzeme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.UpdateTalepMalzeme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Queries.GetTalepMalzemeByTalepId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.CheckTalep;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.CreateTalep;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.CreateTalepTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.DeleteTalep;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.UpdateTalep;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.UpdateTalepBySatis;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepDetailById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepKontrolList;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepsByTalepId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepTeklifCompare;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTeklifTalepFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTekliTalepFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TalepsController : ControllerBase
    {
        private readonly IMediator _mediator;
        public TalepsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpDelete("{Id}")]
        public async Task<IActionResult> Delete([FromRoute] DeleteTalepCommandRequest deleteTalepCommandRequest)
        {
            SingleResponse<DeleteTalepCommandResponse> response = await _mediator.Send(deleteTalepCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("talep-filter")]
        //FromQuery, 
        public async Task<IActionResult> Gets([FromBody] GetTalepFilterQueryRequest getTalepFilterQueryRequest)
        {
            PagedResponse<GetTalepFilterQueryResponse> response = await _mediator.Send(getTalepFilterQueryRequest);
            return Ok(response);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById([FromRoute] GetTalepByIdQueryRequest getTalepByIdQueryRequest)
        {
            SingleResponse<GetTalepByIdQueryResponse> response = await _mediator.Send(getTalepByIdQueryRequest);
            return Ok(response);
        }

        [HttpGet("{Id}/detail")]
        public async Task<IActionResult> GetDetailById([FromRoute] GetTalepDetailByIdQueryRequest getTalepDetailByIdQueryRequest)
        {
            SingleResponse<GetTalepDetailByIdQueryResponse> response = await _mediator.Send(getTalepDetailByIdQueryRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateTalepCommandRequest createTalepCommandRequest)
        {
            SingleResponse<CreateTalepCommandResponse> response = await _mediator.Send(createTalepCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateTalepCommandRequest updateTalepCommandRequest)
        {
            SingleResponse<UpdateTalepCommandResponse> response = await _mediator.Send(updateTalepCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPut("satis")]
        public async Task<IActionResult> UpdateBySatis([FromBody] UpdateTalepBySatisCommandRequest updateTalepBySatisCommandRequest)
        {
            SingleResponse<UpdateTalepBySatisCommandResponse> response = await _mediator.Send(updateTalepBySatisCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("{TalepId}/malzeme/assignOrCancel")]
        public async Task<IActionResult> AssignMalzeme([FromBody] AssignTalepMalzemeCommandRequest assignTalepMalzemeCommandRequest, [FromRoute] long TalepId)
        {
            assignTalepMalzemeCommandRequest.TalepId = TalepId;
            SingleResponse<AssignTalepMalzemeCommandResponse> response = await _mediator.Send(assignTalepMalzemeCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("{TalepId}/malzeme/filter")]
        public async Task<IActionResult> FilterMalzeme([FromQuery] GetTalepMalzemeByTalepIdCommandRequest getTalepMalzemeByTalepIdCommandRequest, [FromRoute] long TalepId)
        {
            getTalepMalzemeByTalepIdCommandRequest.TalepId = TalepId;
            PagedResponse<GetTalepMalzemeByTalepIdCommandResponse> response = await _mediator.Send(getTalepMalzemeByTalepIdCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("{TalepId}/malzeme")]
        public async Task<IActionResult> CreateMalzeme([FromBody] CreateTalepMalzemeRequest createTalepMalzemeRequest, [FromRoute] long TalepId)
        {
            createTalepMalzemeRequest.TalepId = TalepId;
            SingleResponse<CreateTalepMalzemeResponse> response = await _mediator.Send(createTalepMalzemeRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPut("{TalepId}/malzeme")]
        public async Task<IActionResult> UpdateMalzeme([FromBody] UpdateTalepMalzemeCommandRequest updateTalepMalzemeCommandRequest, [FromRoute] long TalepId)
        {
            updateTalepMalzemeCommandRequest.TalepId = TalepId;
            SingleResponse<UpdateTalepMalzemeCommandResponse> response = await _mediator.Send(updateTalepMalzemeCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("{TalepId}/dokuman")]
        public async Task<IActionResult> UploadDokuman([FromQuery, FromForm] UploadTalepDokumanCommandRequest uploadTalepDokumanCommandRequest, [FromRoute] long TalepId)
        {
            uploadTalepDokumanCommandRequest.TalepId = TalepId;
            SingleResponse<UploadTalepDokumanCommandResponse> response = await _mediator.Send(uploadTalepDokumanCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("{TalepId}/dokuman")]
        public async Task<IActionResult> GetDokuman([FromQuery] GetTalepDokumanByTalepIdQueryRequest getTalepDokumanByTalepIdQueryRequest, [FromRoute] long TalepId)
        {
            getTalepDokumanByTalepIdQueryRequest.TalepId = TalepId;
            ListResponse<GetTalepDokumanByTalepIdQueryResponse> response = await _mediator.Send(getTalepDokumanByTalepIdQueryRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("{TalepId}/create-teklif")]
        public async Task<IActionResult> CreateTalepTedarikci([FromBody] CreateTalepTedarikciCommandRequest createTalepTedarikciCommandRequest, long TalepId)
        {
            createTalepTedarikciCommandRequest.TalepId = TalepId;
            SingleResponse<CreateTalepTedarikciCommandResponse> response = await _mediator.Send(createTalepTedarikciCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("{TalepId}/teklif")]
        public async Task<IActionResult> GetTeklifs([FromRoute] long TalepId, [FromQuery] GetTeklifTalepFilterQueryRequest getTeklifTalepFilterQueryRequest)
        {
            getTeklifTalepFilterQueryRequest.TalepId = TalepId;
            PagedResponse<GetTeklifTalepFilterQueryResponse> response = await _mediator.Send(getTeklifTalepFilterQueryRequest);
            return Ok(response);
        }

        // [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("{TalepId}/karsilastirma")]
        public async Task<IActionResult> GetTalepsKarsilastirma([FromRoute] long TalepId, [FromQuery] GetTalepTeklifCompareQueryRequest getTalepTeklifCompareQueryRequest)
        {
            getTalepTeklifCompareQueryRequest.TalepId = TalepId;
            SingleResponse<GetTalepTeklifCompareQueryResponse> response = await _mediator.Send(getTalepTeklifCompareQueryRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("{TalepId}/yorum")]
        public async Task<IActionResult> CreateTalepMalzemeDetayYorums([FromRoute] long TalepId, [FromBody] CreateTalepMalzemeDetayYorumCommandRequest createTalepMalzemeDetayYorumCommandRequest)
        {
            createTalepMalzemeDetayYorumCommandRequest.TalepId = TalepId;
            SingleResponse<CreateTalepMalzemeDetayYorumCommandResponse> response = await _mediator.Send(createTalepMalzemeDetayYorumCommandRequest);
            return Ok(response);
        }

        [HttpGet("{TalepId}/yorum")]
        public async Task<IActionResult> CreateTalepMalzemeDetayYorums([FromRoute] long TalepId, [FromQuery] GetTalepMalzemeDetayYorumsByIdQueryRequest getTalepMalzemeDetayYorumsByIdQueryRequest)
        {
            getTalepMalzemeDetayYorumsByIdQueryRequest.TalepId = TalepId;
            ListResponse<GetTalepMalzemeDetayYorumsByIdQueryResponse> response = await _mediator.Send(getTalepMalzemeDetayYorumsByIdQueryRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("{TalepId}/talepMalzemeDetay")]
        public async Task<IActionResult> UpdateTalepMalzemeDetay([FromRoute] long TalepId, [FromBody] UpdateRangeTMDCommandRequest updateRangeTMDCommandRequest)
        {
            //updateRangeTMDCommandRequest.TalepId = TalepId;
            SingleResponse<UpdateRangeTMDCommandResponse> response = await _mediator.Send(updateRangeTMDCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("{TalepId}/check")]
        public async Task<IActionResult> CheckTalep([FromRoute] long TalepId, [FromBody] CheckTalepCommandRequest checkTalepCommandRequest)
        {
            checkTalepCommandRequest.TalepId = TalepId;
            SingleResponse<CheckTalepCommandResponse> response = await _mediator.Send(checkTalepCommandRequest);
            return Ok(response);
        }

        [HttpGet("{TalepId}/detay")]
        public async Task<IActionResult> GetTalepDetays([FromRoute] long TalepId, [FromQuery] GetTalepDetayByTalepIdQueryRequest getTalepDetayByTalepIdQueryRequest)
        {
            getTalepDetayByTalepIdQueryRequest.TalepId = TalepId;
            ListResponse<GetTalepDetayByTalepIdQueryResponse> response = await _mediator.Send(getTalepDetayByTalepIdQueryRequest);
            return Ok(response);
        }

        // [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("{TalepId}/alt-taleps")]
        public async Task<IActionResult> GetAltTaleps([FromRoute] long TalepId, [FromQuery] GetTalepsByTalepIdQueryRequest getTalepsByTalepIdQueryRequest)
        {
            getTalepsByTalepIdQueryRequest.TalepId = TalepId;
            PagedResponse<GetTalepsByTalepIdQueryResponse> response = await _mediator.Send(getTalepsByTalepIdQueryRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("kontrol-list")]
        public async Task<IActionResult> GetAltTaleps([FromQuery] GetTalepKontrolListQueryRequest getTalepKontrolListQueryRequest)
        {
            PagedResponse<GetTalepKontrolListQueryResponse> response = await _mediator.Send(getTalepKontrolListQueryRequest);
            return Ok(response);
        }
    }
}
