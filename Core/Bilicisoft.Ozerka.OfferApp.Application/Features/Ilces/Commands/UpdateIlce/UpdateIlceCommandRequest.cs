using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Commands.UpdateIlce
{
    public class UpdateIlceCommandRequest : IRequest<UpdateIlceCommandResponse>
    {
        public long Id { get; set; }
        public string IlceName { get; set; }
        public long SehirId { get; set; }
    }
}