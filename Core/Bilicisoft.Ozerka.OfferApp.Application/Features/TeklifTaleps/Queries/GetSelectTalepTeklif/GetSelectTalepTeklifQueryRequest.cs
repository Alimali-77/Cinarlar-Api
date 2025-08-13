using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetSelectTalepTeklif
{
    public class GetSelectTalepTeklifQueryRequest : IRequest<SingleResponse<GetSelectTalepTeklifQueryResponse>>
    {
        public long TalepId { get; set; }
    }
}
