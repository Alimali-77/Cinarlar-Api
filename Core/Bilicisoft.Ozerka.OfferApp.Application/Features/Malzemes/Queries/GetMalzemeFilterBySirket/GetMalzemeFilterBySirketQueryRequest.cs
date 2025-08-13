using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilterBySirket
{
    public class GetMalzemeFilterBySirketQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetMalzemeFilterBySirketQueryResponse>>
    {
        public long SirketId { get; set; }
    }
}