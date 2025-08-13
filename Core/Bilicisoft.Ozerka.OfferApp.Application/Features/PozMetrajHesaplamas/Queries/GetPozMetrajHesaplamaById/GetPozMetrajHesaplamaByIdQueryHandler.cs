// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajHesaplamas\Queries\GetPozMetrajHesaplamaById\GetPozMetrajHesaplamaByIdQueryHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Queries.GetPozMetrajHesaplamaById
{
    public class GetPozMetrajHesaplamaByIdQueryHandler : IRequestHandler<GetPozMetrajHesaplamaByIdQueryRequest, GetPozMetrajHesaplamaByIdQueryResponse>
    {
        private readonly IPozMetrajHesaplamaService _pozMetrajHesaplamaService;

        public GetPozMetrajHesaplamaByIdQueryHandler(IPozMetrajHesaplamaService pozMetrajHesaplamaService)
        {
            _pozMetrajHesaplamaService = pozMetrajHesaplamaService;
        }

        public async Task<GetPozMetrajHesaplamaByIdQueryResponse> Handle(GetPozMetrajHesaplamaByIdQueryRequest request, CancellationToken cancellationToken)
        {
            try
            {
                var hesaplamalar = await _pozMetrajHesaplamaService.GetByPozMetrajIdAsync(request.Id, cancellationToken);
                var hesaplama = hesaplamalar.FirstOrDefault(h => h.Id == request.Id);

                return new GetPozMetrajHesaplamaByIdQueryResponse
                {
                    Hesaplama = hesaplama,
                    IsSuccess = hesaplama != null
                };
            }
            catch (Exception ex)
            {
                return new GetPozMetrajHesaplamaByIdQueryResponse
                {
                    Hesaplama = null,
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                };
            }
        }
    }
}