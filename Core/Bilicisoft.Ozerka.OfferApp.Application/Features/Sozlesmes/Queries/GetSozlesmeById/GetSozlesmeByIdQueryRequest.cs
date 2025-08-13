using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Queries.GetSozlesmeById
{
    public class GetSozlesmeByIdQueryRequest : IRequest<GetSozlesmeByIdQueryResponse>
    {
        public long Id { get; set; }
    }
}