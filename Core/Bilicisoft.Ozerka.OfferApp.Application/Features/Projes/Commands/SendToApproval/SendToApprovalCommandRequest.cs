using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.SendToApproval
{

    public class SendToApprovalCommandRequest : IRequest<SendToApprovalCommandResponse>
    {
        public long ProjeId { get; set; }
        public string Aciklama { get; set; }
    }
}
