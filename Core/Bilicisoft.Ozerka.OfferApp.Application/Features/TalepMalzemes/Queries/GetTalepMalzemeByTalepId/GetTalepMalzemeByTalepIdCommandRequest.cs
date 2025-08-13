using Bilicisoft.Ozerka.OfferApp.Application.RequestParameters;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Queries.GetTalepMalzemeByTalepId
{
    public class GetTalepMalzemeByTalepIdCommandRequest : PageableQueryRequest, IRequest<PagedResponse<GetTalepMalzemeByTalepIdCommandResponse>>
    {
        public bool IsTeklif { get; set; } = false;
        public bool IsAll { get; set; } = false;
        //public long UserId { get; set; }
        public long TalepId { get; set; }
    }
}
