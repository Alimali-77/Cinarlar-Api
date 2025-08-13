using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetDepoByStoks
{
    public class GetDepoByStoksQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetDepoByStoksQueryResponse>>
    {
        public long DepoId { get; set; }
    }
}
