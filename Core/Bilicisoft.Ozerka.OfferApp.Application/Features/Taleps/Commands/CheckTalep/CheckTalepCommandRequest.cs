using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.CheckTalep
{
    public class CheckTalepCommandRequest : IRequest<SingleResponse<CheckTalepCommandResponse>>
    {
        public long TalepId { get; set; }
        public EnumTalepDurum EnumTalepDurum { get; set; }
        public string? Aciklama { get; set; } = "";
    }
}
