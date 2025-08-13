using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetUserFilter
{
    public class GetUserFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetUserFilterQueryResponse>>
    {
        public bool IsSatis { get; set; } = false;
    }
}
