using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepByTedarikci
{
    public class GetTalepByTedarikciQueryRequest : IRequest<SingleResponse<GetTalepByTedarikciQueryResponse>>
    {
        public string TalepGuid { get; set; }
        public string TedarikciGuid { get; set; }
    }
}
