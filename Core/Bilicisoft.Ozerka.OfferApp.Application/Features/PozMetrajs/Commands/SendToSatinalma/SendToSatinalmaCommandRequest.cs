using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.SendToSatinalma
{
    public class SendToSatinalmaCommandRequest : IRequest<SendToSatinalmaCommandResponse>
    {
        public List<long> PozMetrajIds { get; set; }
    }
}