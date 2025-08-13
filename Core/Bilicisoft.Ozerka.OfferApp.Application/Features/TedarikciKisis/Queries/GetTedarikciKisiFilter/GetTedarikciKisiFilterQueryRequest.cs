using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKisis.Queries.GetTedarikciKisiFilter
{
    public class GetTedarikciKisiFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetTedarikciKisiFilterQueryResponse>>
    {
        public long TedarikciId { get; set; }
    }
}
