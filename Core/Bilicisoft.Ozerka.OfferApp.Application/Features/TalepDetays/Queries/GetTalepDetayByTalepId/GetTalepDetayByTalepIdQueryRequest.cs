using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDetays.Queries.GetTalepDetayByTalepId
{
    public class GetTalepDetayByTalepIdQueryRequest : IRequest<ListResponse<GetTalepDetayByTalepIdQueryResponse>>
    {
        public long TalepId { get; set; }
        public long UstTalepId { get; set; }
    }
}
