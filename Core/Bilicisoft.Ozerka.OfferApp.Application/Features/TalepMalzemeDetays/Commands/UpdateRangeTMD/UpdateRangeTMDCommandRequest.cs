using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetays.Commands.UpdateRangeTMD
{
    public class UpdateRangeTMDCommandRequest : IRequest<SingleResponse<UpdateRangeTMDCommandResponse>>
    {
        public List<long> OldIds { get; set; }
        public List<long> Ids { get; set; }
    }
}
