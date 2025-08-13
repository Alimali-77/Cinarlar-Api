using Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Commands.CreateIl;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Commands.CreateIlce
{
    public class CreateIlceCommandRequest : IRequest<CreateIlceCommandResponse>
    {
        public string IlceName { get; set; }
        public long SehirId { get; set; }
    }
}