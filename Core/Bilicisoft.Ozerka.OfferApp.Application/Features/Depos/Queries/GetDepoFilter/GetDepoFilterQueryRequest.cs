using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoFilter
{
    public class GetDepoFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetDepoFilterQueryResponse>>
    {
        public string? Query { get; set; }
    }
}
