using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Queries.GetTalepTeklifByTedarikci
{
    public class GetTalepTeklifByTedarikciQueryRequest : IRequest<ListResponse<GetTalepTeklifByTedarikciQueryResponse>>
    {
        public long TedarikciId { get; set; }
    }
}
