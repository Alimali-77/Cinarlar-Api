using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdareFilter
{
    public class GetIdareFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetIdareFilterQueryResponse>>
    {
    }
}
