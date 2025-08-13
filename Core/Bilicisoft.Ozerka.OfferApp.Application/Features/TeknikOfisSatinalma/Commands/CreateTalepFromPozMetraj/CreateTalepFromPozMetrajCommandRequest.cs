using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeknikOfisSatinalma.Commands.CreateTalepFromPozMetraj
{
    public class CreateTalepFromPozMetrajCommandRequest : IRequest<CreateTalepFromPozMetrajCommandResponse>
    {
        public List<long> PozMetrajIds { get; set; }
    }

}