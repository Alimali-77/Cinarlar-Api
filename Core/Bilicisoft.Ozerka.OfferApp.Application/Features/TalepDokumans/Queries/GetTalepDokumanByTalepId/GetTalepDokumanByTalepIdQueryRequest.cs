using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDokumans.Queries.GetTalepDokumanByTalepId
{
    public class GetTalepDokumanByTalepIdQueryRequest : IRequest<ListResponse<GetTalepDokumanByTalepIdQueryResponse>>
    {
        public long TalepId { get; set; }
        public long? UstTalepId { get; set; }
    }
}
