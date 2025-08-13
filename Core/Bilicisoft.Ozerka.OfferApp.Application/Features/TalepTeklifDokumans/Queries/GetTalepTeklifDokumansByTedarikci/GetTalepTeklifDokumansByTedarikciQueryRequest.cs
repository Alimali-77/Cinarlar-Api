using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifDokumans.Queries.GetTalepTeklifDokumansByTedarikci
{
    public class GetTalepTeklifDokumansByTedarikciQueryRequest : PageableQueryRequest, IRequest<PagedResponse<GetTalepTeklifDokumansByTedarikciQueryResponse>>
    {
        public long TedarikciId { get; set; }
    }
}
