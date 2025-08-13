using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciByKategori
{
    public class GetTedarikciByKategoriQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetTedarikciByKategoriQueryResponse>>
    {
        public long TalepId { get; set; }
        public long? SirketId { get; set; } // New property to filter by SirketId
    }
}
