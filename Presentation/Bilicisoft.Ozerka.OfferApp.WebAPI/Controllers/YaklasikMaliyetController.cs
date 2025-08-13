using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Commands.CreateYaklasikMaliyet;
using Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Commands.UpdateYaklasikMaliyet;
using Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetYaklasikMaliyetById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetYaklasikMaliyetFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetYaklasikMaliyetOzet;
using Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetPursantajTablosu;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;
using System;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class YaklasikMaliyetController : ControllerBase
    {
        private readonly IMediator _mediator;

        public YaklasikMaliyetController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost("filter")]
        public async Task<IActionResult> GetFilter([FromBody] GetYaklasikMaliyetFilterQueryRequest request)
        {
            try
            {
                // Ensure valid page/size values
                if (request.Page <= 0) request.Page = 1;
                if (request.Size <= 0) request.Size = 10;

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(new GetYaklasikMaliyetFilterQueryResponse
                {
                    TotalCount = 0,
                    Datas = new System.Collections.Generic.List<YaklasikMaliyetListVM>()
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var request = new GetYaklasikMaliyetByIdQueryRequest { Id = id };
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(new GetYaklasikMaliyetByIdQueryResponse
                {
                    YaklasikMaliyet = null
                });
            }
        }

        [HttpGet("ozet/{id}")]
        public async Task<IActionResult> GetOzet(long id)
        {
            try
            {
                var request = new GetYaklasikMaliyetOzetQueryRequest { YaklasikMaliyetId = id };
                var response = await _mediator.Send(request);

                // Handle null response
                if (response.Ozet == null)
                {
                    return Ok(new GetYaklasikMaliyetOzetQueryResponse
                    {
                        Ozet = new YaklasikMaliyetOzetVM
                        {
                            ProjePozSayisi = 0,
                            ProjeMahalSayisi = 0,
                            MetrajGirilmeyenMahalSayisi = 0,
                            MahaldekiPozSayisi = 0,
                            MahaldekiMiktariSifirOlanPozSayisi = 0,
                            AltYukleniciyeAtananPozSayisi = 0,
                            BostaPozSayisi = 0,
                            InsaatVeAltyapiImalatlariToplamTutar = 0,
                            MekanikImalatlarToplamTutar = 0,
                            InsaatMekanikAltyapiPursantajToplam = 0,
                            InsaatMekanikAltyapiMaliyetToplam = 0
                        }
                    });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(new GetYaklasikMaliyetOzetQueryResponse
                {
                    Ozet = new YaklasikMaliyetOzetVM
                    {
                        ProjePozSayisi = 0,
                        ProjeMahalSayisi = 0,
                        MetrajGirilmeyenMahalSayisi = 0,
                        MahaldekiPozSayisi = 0,
                        MahaldekiMiktariSifirOlanPozSayisi = 0,
                        AltYukleniciyeAtananPozSayisi = 0,
                        BostaPozSayisi = 0,
                        InsaatVeAltyapiImalatlariToplamTutar = 0,
                        MekanikImalatlarToplamTutar = 0,
                        InsaatMekanikAltyapiPursantajToplam = 0,
                        InsaatMekanikAltyapiMaliyetToplam = 0
                    }
                });
            }
        }

        [HttpGet("pursantaj/{id}")]
        public async Task<IActionResult> GetPursantaj(long id)
        {
            try
            {
                var request = new GetPursantajTablosuQueryRequest { YaklasikMaliyetId = id };
                var response = await _mediator.Send(request);

                // Extra check to avoid null response
                if (response.Pursantaj == null)
                {
                    return Ok(new GetPursantajTablosuQueryResponse
                    {
                        Pursantaj = new PursantajTablosuVM
                        {
                            InsaatYuzdesi = 0,
                            MakinaTesisatiYuzdesi = 0,
                            ElektrikYuzdesi = 0,
                            AltyapiYuzdesi = 0
                        }
                    });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(new GetPursantajTablosuQueryResponse
                {
                    Pursantaj = new PursantajTablosuVM
                    {
                        InsaatYuzdesi = 0,
                        MakinaTesisatiYuzdesi = 0,
                        ElektrikYuzdesi = 0,
                        AltyapiYuzdesi = 0
                    }
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateYaklasikMaliyetCommandRequest request)
        {
            try
            {
                // Ensure non-null strings
                request.Ad = request.Ad ?? "";
                request.Aciklama = request.Aciklama ?? "";

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(new CreateYaklasikMaliyetCommandResponse
                {
                    IsSuccess = false,
                    Id = 0
                });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateYaklasikMaliyetCommandRequest request)
        {
            try
            {
                // Ensure non-null strings
                request.Ad = request.Ad ?? "";
                request.Aciklama = request.Aciklama ?? "";

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return Ok(new UpdateYaklasikMaliyetCommandResponse
                {
                    IsSuccess = false
                });
            }
        }
    }
}