using Bilicisoft.Ozerka.OfferApp.Application.Features.Auth.Commands;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Queries.GetSTTFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Queries.GetSTTListFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayKontrols.Queries.GetTMDKFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SiparisController : ControllerBase
    {
        private readonly IMediator _mediator;
        public SiparisController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet]
        public async Task<IActionResult> Gets([FromQuery] GetSTTFilterQueryRequest getSTTFilterQueryRequest)
        {
            PagedResponse<GetSTTFilterQueryResponse> respone = await _mediator.Send(getSTTFilterQueryRequest);
            return Ok(respone);
        }

        // GetSTTListFilterQueryRequest
        [Authorize(AuthenticationSchemes = "User")]
        [HttpGet("list")]
        public async Task<IActionResult> GetListFilter([FromQuery] GetSTTListFilterQueryRequest getSTTListFilterQueryRequest)
        {
            PagedResponse<GetSTTListFilterQueryResponse> respone = await _mediator.Send(getSTTListFilterQueryRequest);
            return Ok(respone);
        }

        // GetTMDKFilterQueryRequest
        [HttpGet("malzeme")]
        public async Task<IActionResult> GetSiparisMalzeme([FromQuery] GetTMDKFilterQueryRequest getTMDKFilterQueryRequest)
        {
            PagedResponse<GetTMDKFilterQueryResponse> respone = await _mediator.Send(getTMDKFilterQueryRequest);
            return Ok(respone);
        }
    }
}
