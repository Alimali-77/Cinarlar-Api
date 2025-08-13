using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Queries.GetSozlesmeBilgileriRaporu
{
    public class GetSozlesmeBilgileriRaporuQueryHandler : IRequestHandler<GetSozlesmeBilgileriRaporuQueryRequest, GetSozlesmeBilgileriRaporuQueryResponse>
    {
        private readonly ISozlesmeService _sozlesmeService;

        public GetSozlesmeBilgileriRaporuQueryHandler(ISozlesmeService sozlesmeService)
        {
            _sozlesmeService = sozlesmeService;
        }

        public async Task<GetSozlesmeBilgileriRaporuQueryResponse> Handle(GetSozlesmeBilgileriRaporuQueryRequest request, CancellationToken cancellationToken)
        {
            var rapor = await _sozlesmeService.GetSozlesmeBilgileriRaporuAsync(request.SozlesmeId, cancellationToken);

            return new GetSozlesmeBilgileriRaporuQueryResponse
            {
                Rapor = rapor
            };
        }
    }
}