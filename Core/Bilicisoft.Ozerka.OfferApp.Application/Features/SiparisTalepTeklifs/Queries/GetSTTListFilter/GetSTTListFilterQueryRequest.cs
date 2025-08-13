using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Queries.GetSTTListFilter
{
    public class GetSTTListFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetSTTListFilterQueryResponse>>
    {
        public string? TedarikciAd { get; set; }
    }
}
