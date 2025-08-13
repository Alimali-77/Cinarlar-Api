using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilterByKategori
{
    public class GetMalzemeFilterByKategoriQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetMalzemeFilterByKategoriQueryResponse>>
    {
        public long KategoriId { get; set; }
        public long? SirketId { get; set; } // New property
        public bool? HasSirket { get; set; } // New property
    }
}