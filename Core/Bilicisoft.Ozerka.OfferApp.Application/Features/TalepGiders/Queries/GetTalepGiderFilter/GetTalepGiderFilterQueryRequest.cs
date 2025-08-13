using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepGiders.Queries.GetTalepGiderFilter
{
    public class GetTalepGiderFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetTalepGiderFilterQueryResponse>>
    {
        public long TalepId { get; set; }
    }
}
