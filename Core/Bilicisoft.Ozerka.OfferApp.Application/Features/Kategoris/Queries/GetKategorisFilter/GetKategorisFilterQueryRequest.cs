using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategorisFilter
{
    public class GetKategorisFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetKategorisFilterQueryResponse>>
    {
    }
}
