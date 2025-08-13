using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Queries.GetAltYukleniciSozlesmeBilgileriRaporu
{
    public class GetAltYukleniciSozlesmeBilgileriRaporuQueryRequest : IRequest<GetAltYukleniciSozlesmeBilgileriRaporuQueryResponse>
    {
        public long AltYukleniciSozlesmeId { get; set; }
    }
}