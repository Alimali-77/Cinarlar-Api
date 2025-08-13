// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Queries\GetPozMetrajHesaplamasByPozMetrajId\GetPozMetrajHesaplamasByPozMetrajIdQueryHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Queries.GetPozMetrajHesaplamasByPozMetrajId
{
    public class GetPozMetrajHesaplamasByPozMetrajIdQueryHandler : IRequestHandler<GetPozMetrajHesaplamasByPozMetrajIdQueryRequest, GetPozMetrajHesaplamasByPozMetrajIdQueryResponse>
    {
        private readonly IPozMetrajHesaplamaService _pozMetrajHesaplamaService;

        public GetPozMetrajHesaplamasByPozMetrajIdQueryHandler(IPozMetrajHesaplamaService pozMetrajHesaplamaService)
        {
            _pozMetrajHesaplamaService = pozMetrajHesaplamaService;
        }

        public async Task<GetPozMetrajHesaplamasByPozMetrajIdQueryResponse> Handle(GetPozMetrajHesaplamasByPozMetrajIdQueryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var hesaplamalar = await _pozMetrajHesaplamaService.GetByPozMetrajIdAsync(request.PozMetrajId, cancellationToken);
                var toplamMiktar = await _pozMetrajHesaplamaService.CalculateTotalMiktarAsync(request.PozMetrajId, cancellationToken);

                return new GetPozMetrajHesaplamasByPozMetrajIdQueryResponse
                {
                    Hesaplamalar = hesaplamalar,
                    ToplamMiktar = toplamMiktar,
                    IsSuccess = true
                };
            }
            catch (Exception)
            {
                return new GetPozMetrajHesaplamasByPozMetrajIdQueryResponse
                {
                    Hesaplamalar = new List<Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajHesaplamas.PozMetrajHesaplamaVM>(),
                    ToplamMiktar = 0,
                    IsSuccess = false
                };
            }
        }
    }
}