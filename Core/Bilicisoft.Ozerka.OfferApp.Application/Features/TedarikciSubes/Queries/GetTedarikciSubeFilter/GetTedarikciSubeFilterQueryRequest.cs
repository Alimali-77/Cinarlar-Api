using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciSubes.Queries.GetTedarikciSubeFilter
{
    public class GetTedarikciSubeFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetTedarikciSubeFilterQueryResponse>>
    {
        public long TedarikciId { get; set; }
    }
}
