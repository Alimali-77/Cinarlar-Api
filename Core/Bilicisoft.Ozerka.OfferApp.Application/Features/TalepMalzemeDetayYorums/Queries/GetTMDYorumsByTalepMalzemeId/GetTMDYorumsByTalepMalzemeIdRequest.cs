using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayYorums.Queries.GetTMDYorumsByTalepMalzemeId
{
    public class GetTMDYorumsByTalepMalzemeIdRequest : IRequest<ListResponse<GetTMDYorumsByTalepMalzemeIdResponse>>
    {
        public long TalepId { get; set; }
    }
}
