using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciFilter
{
    public class GetTedarikciFilterQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetTedarikciFilterQueryResponse>>
    {
        public string? Query { get; set; }
        public KategoriFilterSearchVM? SearchModel { get; set; }
        public long? SirketId { get; set; } // New property to filter by SirketId
    }
}