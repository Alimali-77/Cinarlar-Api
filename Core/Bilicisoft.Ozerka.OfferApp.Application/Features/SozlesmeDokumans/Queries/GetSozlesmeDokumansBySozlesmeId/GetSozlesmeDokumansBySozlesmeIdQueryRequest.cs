using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SozlesmeDokumans.Queries.GetSozlesmeDokumansBySozlesmeId
{
    public class GetSozlesmeDokumansBySozlesmeIdQueryRequest : IRequest<GetSozlesmeDokumansBySozlesmeIdQueryResponse>
    {
        public long SozlesmeId { get; set; }
    }
}