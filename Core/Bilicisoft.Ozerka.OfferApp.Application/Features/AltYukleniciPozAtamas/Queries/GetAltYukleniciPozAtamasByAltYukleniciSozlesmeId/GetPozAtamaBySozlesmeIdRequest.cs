using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Queries.GetAltYukleniciPozAtamasByAltYukleniciSozlesmeId
{
    public class GetAltYukleniciPozAtamasByAltYukleniciSozlesmeIdQueryRequest : IRequest<GetAltYukleniciPozAtamasByAltYukleniciSozlesmeIdQueryResponse>
    {
        public long AltYukleniciSozlesmeId { get; set; }
    }
}
