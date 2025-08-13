using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikciFilter
{
    public class GetSirketTedarikciFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetSirketTedarikciFilterQueryResponse>>
    {
        public long? SirketId { get; set; }
        public long? TedarikciId { get; set; }
    }
}