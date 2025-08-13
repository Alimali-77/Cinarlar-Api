using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Claims.Queries.GetClaims
{
    public class GetClaimsQueryRequest : IRequest<ListResponse<GetClaimsQueryResponse>>
    {

    }
}
