using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilter
{
    public class GetMalzemeFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetMalzemeFilterQueryResponse>>
    {
        public bool IsHizmet { get; set; } = false;
        public bool IsFavori { get; set; } = false;
        public string? Query { get; set; }
        public long? SirketId { get; set; } // New property
        public bool? HasSirket { get; set; } // New property to filter by whether SirketId is null or not
    }
}