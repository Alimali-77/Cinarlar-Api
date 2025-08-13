using Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Commands.CreateOrUpdateSTT;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Queries.GetSTTByIrsaliyeNo;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayYorums.Queries.GetTMDYorumsByTalepMalzemeId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Commands;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Commands.UploadTalepTeklifDokuman;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Queries.GetTalepTeklifDetay;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Queries.GetTalepTeklifDokumansByTalepTeklifId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Commands.CreateTalepTeklif;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Commands.SelectTalepTeklif;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetSelectTalepTeklif;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepByTedarikci;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepTeklifMalzemeDetay;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepTeklifResume;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class TeklifsController : ControllerBase
    {
        private readonly IMediator _mediator;
       public TeklifsController(
            IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("{TalepTeklifId}/dokuman")]
        public async Task<IActionResult> UploadTalepTeklifDokuman([FromRoute] long TalepTeklifId, [FromQuery] UploadTalepTeklifDokumanCommandRequest uploadTalepTeklifDokumanCommandRequest)
        {
            uploadTalepTeklifDokumanCommandRequest.TalepTeklifId = TalepTeklifId;
            SingleResponse<UploadTalepTeklifDokumanCommandResponse> response = await _mediator.Send(uploadTalepTeklifDokumanCommandRequest);
            return Ok(response);
        }

        [HttpGet("{TalepTeklifId}/dokuman")]
        public async Task<IActionResult> GetTalepTeklifDokuman([FromRoute] long TalepTeklifId, [FromQuery] GetTalepTeklifDokumansByTalepTeklifIdQueryRequest getTalepTeklifDokumansByTalepTeklifIdQueryRequest)
        {
            getTalepTeklifDokumansByTalepTeklifIdQueryRequest.TalepTeklifId = TalepTeklifId;
            PagedResponse<GetTalepTeklifDokumansByTalepTeklifIdQueryResponse> response = await _mediator.Send(getTalepTeklifDokumansByTalepTeklifIdQueryRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("{Id}/talep-teklif-siparis")]
        public async Task<IActionResult> CreateOrUpdateSTT([FromRoute] long Id, [FromBody] CreateOrUpdateSTTCommandRequest createOrUpdateSTTCommandRequest)
        {
            createOrUpdateSTTCommandRequest.Id = Id;
            SingleResponse<CreateOrUpdateSTTCommandResponse> response = await _mediator.Send(createOrUpdateSTTCommandRequest);
            return Ok(response);
        }

        [HttpGet("{TalepTeklifId}/talep-teklif-siparis/{IrsaliyeNo}")]
        public async Task<IActionResult> GetSTTById([FromRoute] GetSTTByIrsaliyeNoQueryRequest getSTTByIrsaliyeNoQueryRequest)
        {
            SingleResponse<GetSTTByIrsaliyeNoQueryResponse> response = await _mediator.Send(getSTTByIrsaliyeNoQueryRequest);
            return Ok(response);
        }

        [HttpPost("{Id}/talep-malzeme-detay")]
        public async Task<IActionResult> UpdateTeklifByTmd([FromRoute] long Id, [FromBody] UpdateTMDCommandRequest updateTMDCommandRequest)
        {
            updateTMDCommandRequest.Id = Id;
            SingleResponse<UpdateTMDCommandResponse> response = await _mediator.Send(updateTMDCommandRequest);
            return Ok(response);
        }

        [HttpGet("resume")]
        public async Task<IActionResult> GetTalepTeklifResume([FromQuery] GetTalepTeklifResumeQueryRequest getTalepTeklifResumeQueryRequest)
        {
            SingleResponse<GetTalepTeklifResumeQueryResponse> response = await _mediator.Send(getTalepTeklifResumeQueryRequest);
            return Ok(response);
        }

        [HttpGet]
        public async Task<IActionResult> GetTalepByTalepGuidAndTedarikciGuid([FromQuery] GetTalepByTedarikciQueryRequest getTalepByTedarikciQueryRequest)
        {
            SingleResponse<GetTalepByTedarikciQueryResponse> response = await _mediator.Send(getTalepByTedarikciQueryRequest);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromForm] CreateTalepTeklifCommandRequest createTalepTeklifCommandRequest)
        {
            SingleResponse<CreateTalepTeklifCommandResponse> response = await _mediator.Send(createTalepTeklifCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("{TalepId}/siparis")]
        public async Task<IActionResult> GetTeklifTalepSelect([FromRoute] GetSelectTalepTeklifQueryRequest getSelectTalepTeklifQueryRequest)
        {
            SingleResponse<GetSelectTalepTeklifQueryResponse> response = await _mediator.Send(getSelectTalepTeklifQueryRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpPost("{Id}/siparis")]
        public async Task<IActionResult> SelectTeklifTalep([FromRoute] long Id, [FromBody] SelectTalepTeklifCommandRequest selectTalepTeklifCommandRequest)
        {
            selectTalepTeklifCommandRequest.Id = Id;
            SingleResponse<SelectTalepTeklifCommandResponse> response = await _mediator.Send(selectTalepTeklifCommandRequest);
            return Ok(response);
        }

        [HttpGet("{TalepTeklifId}/malzeme-detay")]
        public async Task<IActionResult> GetTalepByTalepGuidAndTedarikciGuid([FromRoute] long TalepTeklifId, [FromQuery] GetTalepTeklifMalzemeDetayQueryRequest getTalepTeklifMalzemeDetayQueryRequest)
        {
            getTalepTeklifMalzemeDetayQueryRequest.TalepTeklifId = TalepTeklifId;
            ListResponse<GetTalepTeklifMalzemeDetayQueryResponse> response = await _mediator.Send(getTalepTeklifMalzemeDetayQueryRequest);
            return Ok(response);
        }

        [HttpGet("{Id}/detay")]
        public async Task<IActionResult> GetTalepTeklifDetay([FromRoute] GetTalepTeklifDetayQueryRequest getTalepTeklifDetayQueryRequest)
        {
            SingleResponse<GetTalepTeklifDetayQueryResponse> response = await _mediator.Send(getTalepTeklifDetayQueryRequest);
            return Ok(response);
        }

        [HttpGet("{TalepId}/yorum-control")]
        public async Task<IActionResult> GetTalepMalzemeDetayControlYorums([FromRoute] GetTMDYorumsByTalepMalzemeIdRequest getTMDYorumsByTalepMalzemeIdRequest)
        {
            ListResponse<GetTMDYorumsByTalepMalzemeIdResponse> response = await _mediator.Send(getTMDYorumsByTalepMalzemeIdRequest);
            return Ok(response);
        }

    }
}
