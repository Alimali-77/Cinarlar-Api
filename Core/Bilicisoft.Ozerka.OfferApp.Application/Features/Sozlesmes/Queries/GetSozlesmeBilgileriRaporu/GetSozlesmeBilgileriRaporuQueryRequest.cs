using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Queries.GetSozlesmeBilgileriRaporu
{
    public class GetSozlesmeBilgileriRaporuQueryRequest : IRequest<GetSozlesmeBilgileriRaporuQueryResponse>
    {
        public long SozlesmeId { get; set; }
    }
}