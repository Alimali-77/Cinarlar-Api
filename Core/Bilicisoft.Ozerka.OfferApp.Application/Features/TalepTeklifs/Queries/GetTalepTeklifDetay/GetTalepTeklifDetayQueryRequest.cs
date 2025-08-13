using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Queries.GetTalepTeklifDetay
{
    public class GetTalepTeklifDetayQueryRequest : IRequest<SingleResponse<GetTalepTeklifDetayQueryResponse>>
    {
        public long Id { get; set; }
    }
}
