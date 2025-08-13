using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;
using MediatR;
using System;
using System.Threading;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Queries.GetPursantajTablosu
{
    public class GetPursantajTablosuQueryHandler : IRequestHandler<GetPursantajTablosuQueryRequest, GetPursantajTablosuQueryResponse>
    {
        private readonly IYaklasikMaliyetService _yaklasikMaliyetService;

        public GetPursantajTablosuQueryHandler(IYaklasikMaliyetService yaklasikMaliyetService)
        {
            _yaklasikMaliyetService = yaklasikMaliyetService;
        }

        public async Task<GetPursantajTablosuQueryResponse> Handle(GetPursantajTablosuQueryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var pursantaj = await _yaklasikMaliyetService.GetPursantajTablosuAsync(request.YaklasikMaliyetId, cancellationToken);

                // Return default empty object if null
                if (pursantaj == null)
                {
                    return new GetPursantajTablosuQueryResponse
                    {
                        Pursantaj = new PursantajTablosuVM
                        {
                            InsaatYuzdesi = 0,
                            MakinaTesisatiYuzdesi = 0,
                            ElektrikYuzdesi = 0,
                            AltyapiYuzdesi = 0
                        }
                    };
                }

                return new GetPursantajTablosuQueryResponse
                {
                    Pursantaj = pursantaj
                };
            }
            catch (Exception)
            {
                return new GetPursantajTablosuQueryResponse
                {
                    Pursantaj = new PursantajTablosuVM
                    {
                        InsaatYuzdesi = 0,
                        MakinaTesisatiYuzdesi = 0,
                        ElektrikYuzdesi = 0,
                        AltyapiYuzdesi = 0
                    }
                };
            }
        }
    }
}