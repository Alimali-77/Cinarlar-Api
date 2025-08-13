using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetYaklasikMaliyetOzet
{
    public class GetYaklasikMaliyetOzetQueryHandler : IRequestHandler<GetYaklasikMaliyetOzetQueryRequest, GetYaklasikMaliyetOzetQueryResponse>
    {
        private readonly IYaklasikMaliyetService _yaklasikMaliyetService;

        public GetYaklasikMaliyetOzetQueryHandler(IYaklasikMaliyetService yaklasikMaliyetService)
        {
            _yaklasikMaliyetService = yaklasikMaliyetService;
        }

        public async Task<GetYaklasikMaliyetOzetQueryResponse> Handle(GetYaklasikMaliyetOzetQueryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var ozet = await _yaklasikMaliyetService.GetYaklasikMaliyetOzetAsync(request.YaklasikMaliyetId, cancellationToken);

                // If null, return default empty object
                if (ozet == null)
                {
                    return new GetYaklasikMaliyetOzetQueryResponse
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
                    };
                }

                return new GetYaklasikMaliyetOzetQueryResponse
                {
                    Ozet = ozet
                };
            }
            catch (Exception)
            {
                return new GetYaklasikMaliyetOzetQueryResponse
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
                };
            }
        }
    }
}