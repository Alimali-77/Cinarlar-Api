using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Queries.GetTalepTeklifDokumansByTalepTeklifId
{
    public class GetTalepTeklifDokumansByTalepTeklifIdQueryRequest : IRequest<PagedResponse<GetTalepTeklifDokumansByTalepTeklifIdQueryResponse>>
    {
        public bool IsFatura { get; set; } = false;
        public long SiparisId { get; set; }
        public long TalepTeklifId { get; set; }
    }
}
