using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeFilter
{
    public class GetSantiyeFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetSantiyeFilterQueryResponse>>
    {

    }
}
