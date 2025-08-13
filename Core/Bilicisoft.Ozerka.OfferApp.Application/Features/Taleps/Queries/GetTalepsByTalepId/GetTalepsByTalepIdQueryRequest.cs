using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepsByTalepId
{
    public class GetTalepsByTalepIdQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetTalepsByTalepIdQueryResponse>>
    {
        public long TalepId { get; set; }
    }
}
