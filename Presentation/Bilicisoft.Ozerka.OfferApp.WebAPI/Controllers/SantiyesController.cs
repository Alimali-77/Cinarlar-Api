using Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Commands.CreateSantiye;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Commands.UpdateSantiye;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeBySef;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyesBySirketId;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]s")]
    [ApiController]
    public class SantiyeController : ControllerBase
    {
        private readonly IMediator _mediator;
        public SantiyeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet]
        public async Task<IActionResult> Gets([FromQuery] GetSantiyeFilterQueryRequest getSantiyeFilterQueryRequest)
        {
            PagedResponse<GetSantiyeFilterQueryResponse> response = await _mediator.Send(getSantiyeFilterQueryRequest);
            return Ok(response);
        }

        [HttpGet("{Id}")]
        public async Task<IActionResult> GetById([FromRoute] GetSantiyeByIdQueryRequest getSantiyeByIdQueryRequest)
        {
            SingleResponse<GetSantiyeByIdQueryResponse> response = await _mediator.Send(getSantiyeByIdQueryRequest);
            return Ok(response);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSantiyeCommandRequest createSantiyeCommandRequest)
        {
            SingleResponse<CreateSantiyeCommandResponse> response = await _mediator.Send(createSantiyeCommandRequest);
            return Ok(response);
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateSantiyeCommandRequest updateSantiyeCommandRequest)
        {
            SingleResponse<UpdateSantiyeCommandResponse> response = await _mediator.Send(updateSantiyeCommandRequest);
            return Ok(response);
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("sef")]
        public async Task<IActionResult> GetSefs([FromQuery] GetSantiyeBySefQueryRequest getSantiyeBySefQueryRequest)
        {
            ListResponse<GetSantiyeBySefQueryResponse> response = await _mediator.Send(getSantiyeBySefQueryRequest);
            return Ok(response);
        }

        // New endpoint for getting Şantiyes by Şirket ID
        [HttpGet("sirket/{SirketId}")]
        public async Task<IActionResult> GetBySirketId([FromRoute] GetSantiyesBySirketIdQueryRequest request)
        {
            ListResponse<GetSantiyesBySirketIdQueryResponse> response = await _mediator.Send(request);
            return Ok(response);
        }
    }
}