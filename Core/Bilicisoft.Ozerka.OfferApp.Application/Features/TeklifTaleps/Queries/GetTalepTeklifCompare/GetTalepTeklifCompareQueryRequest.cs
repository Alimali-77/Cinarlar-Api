using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepTeklifCompare
{
    public class GetTalepTeklifCompareQueryRequest : IRequest<SingleResponse<GetTalepTeklifCompareQueryResponse>>
    {
        public long TalepId { get; set; }
    }
}
