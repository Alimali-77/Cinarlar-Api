using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayYorums.Queries.GetTalepMalzemeDetayYorumsById
{
    public class GetTalepMalzemeDetayYorumsByIdQueryRequest : IRequest<ListResponse<GetTalepMalzemeDetayYorumsByIdQueryResponse>>
    {
        public long TalepMalzemeId { get; set; }
        public long TalepId { get; set; }
    }
}
