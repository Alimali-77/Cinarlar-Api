using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepKontrolList
{
    public class GetTalepKontrolListQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetTalepKontrolListQueryResponse>>
    {
    }
}
