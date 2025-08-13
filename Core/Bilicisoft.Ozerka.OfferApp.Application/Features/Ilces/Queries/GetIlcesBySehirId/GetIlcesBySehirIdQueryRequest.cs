using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Queries.GetIlcesBySehirId
{
    public class GetIlcesBySehirIdQueryRequest : IRequest<List<GetIlcesBySehirIdQueryResponse>>
    {
        public long SehirId { get; set; }
    }
}