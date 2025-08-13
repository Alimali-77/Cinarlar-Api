using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikcisBySirket
{
    public class GetSirketTedarikcisBySirketQueryRequest : IRequest<ListResponse<GetSirketTedarikcisBySirketQueryResponse>>
    {
        public long SirketId { get; set; }
    }
}