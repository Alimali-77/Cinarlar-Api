using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayKontrols.Queries.GetTMDKFilter
{
    public class GetTMDKFilterQueryRequest : IRequest<PagedResponse<GetTMDKFilterQueryResponse>>
    {
        public long SiparisId { get; set; }
    }
}
