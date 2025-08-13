using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Queries.GetSTTByIrsaliyeNo
{
    public class GetSTTByIrsaliyeNoQueryRequest : IRequest<SingleResponse<GetSTTByIrsaliyeNoQueryResponse>>
    {
        public long TalepTeklifId { get; set; }
        public string IrsaliyeNo { get; set; }
    }
}
