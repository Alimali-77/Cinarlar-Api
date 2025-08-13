using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.AssignTalepMalzeme
{
    public class AssignTalepMalzemeCommandRequest : IRequest<SingleResponse<AssignTalepMalzemeCommandResponse>>
    {
        public long TalepId { get; set; }
        public bool IsAssign { get; set; }
        public List<long> TalepMalzemeIds { get; set; }
        public long UserId { get; set; }
    }
}
