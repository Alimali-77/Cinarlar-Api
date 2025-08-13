using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepTeklifResume
{
    public class GetTalepTeklifResumeQueryRequest : IRequest<SingleResponse<GetTalepTeklifResumeQueryResponse>>
    {
        public string TalepTeklifNo { get; set; }
    }
}
