using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Queries.GetAltYukleniciSozlesmeById
{
    public class GetAltYukleniciSozlesmeByIdQueryRequest : IRequest<GetAltYukleniciSozlesmeByIdQueryResponse>
    {
        public long Id { get; set; }
    }
}