using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Queries.GetAltYukleniciSozlesmeBilgileriRaporu
{
    public class GetAltYukleniciSozlesmeBilgileriRaporuQueryHandler : IRequestHandler<GetAltYukleniciSozlesmeBilgileriRaporuQueryRequest, GetAltYukleniciSozlesmeBilgileriRaporuQueryResponse>
    {
        private readonly IAltYukleniciSozlesmeService _altYukleniciSozlesmeService;

        public GetAltYukleniciSozlesmeBilgileriRaporuQueryHandler(IAltYukleniciSozlesmeService altYukleniciSozlesmeService)
        {
            _altYukleniciSozlesmeService = altYukleniciSozlesmeService;
        }

        public async Task<GetAltYukleniciSozlesmeBilgileriRaporuQueryResponse> Handle(GetAltYukleniciSozlesmeBilgileriRaporuQueryRequest request, CancellationToken cancellationToken)
        {
            var rapor = await _altYukleniciSozlesmeService.GetAltYukleniciSozlesmeBilgileriRaporuAsync(request.AltYukleniciSozlesmeId, cancellationToken);

            return new GetAltYukleniciSozlesmeBilgileriRaporuQueryResponse
            {
                Rapor = rapor
            };
        }
    }
}