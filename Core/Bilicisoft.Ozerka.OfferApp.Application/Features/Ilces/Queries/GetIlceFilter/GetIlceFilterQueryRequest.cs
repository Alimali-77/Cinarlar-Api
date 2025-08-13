using Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Queries.GetIlFilter;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Queries.GetIlceFilter
{
    public class GetIlceFilterQueryRequest : IRequest<GetIlceFilterQueryResponse>
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public string Query { get; set; }
        public long? SehirId { get; set; }
    }
}