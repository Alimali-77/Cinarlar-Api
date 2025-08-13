using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Commands.AssignPozToAltYuklenici
{
    public class AssignPozToAltYukleniciCommandRequest : IRequest<AssignPozToAltYukleniciCommandResponse>
    {
        public long AltYukleniciSozlesmeId { get; set; }
        public List<long> PozMetrajIds { get; set; }
    }
}
