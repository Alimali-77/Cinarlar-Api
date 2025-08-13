using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Queries.GetTedarikciDokumanFilters
{
    public class GetTedarikciDokumanFiltersQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetTedarikciDokumanFiltersQueryResponse>>
    {
        public long TedarikciId { get; set; }
        public string? Query { get; set; }
    }
}
