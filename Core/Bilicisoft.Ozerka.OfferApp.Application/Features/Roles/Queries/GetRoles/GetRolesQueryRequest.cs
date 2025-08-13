using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Queries.GetRoles
{
    public class GetRolesQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetRolesQueryResponse>>
    {
    }
}
