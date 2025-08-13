using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Queries.GetSTTFilter
{
    public class GetSTTFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetSTTFilterQueryResponse>>
    {
        public bool IsDashboard { get; set; } = false;
    }
}
