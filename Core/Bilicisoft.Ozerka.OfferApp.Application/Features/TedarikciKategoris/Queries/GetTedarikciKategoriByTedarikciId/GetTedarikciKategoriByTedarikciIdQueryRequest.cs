using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKategoris.Queries.GetTedarikciKategoriByTedarikciId
{
    public class GetTedarikciKategoriByTedarikciIdQueryRequest : IRequest<SingleResponse<GetTedarikciKategoriByTedarikciIdQueryResponse>>
    {
        public long UstKategoriId { get; set; }
        public long TedarikciId { get; set; }
    }
}
