using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepTeklifMalzemeDetay
{
    public class GetTalepTeklifMalzemeDetayQueryRequest : IRequest<ListResponse<GetTalepTeklifMalzemeDetayQueryResponse>>
    {
        public long TalepTeklifId { get; set; }
        public long TalepMalzemeId { get; set; }
    }
}
