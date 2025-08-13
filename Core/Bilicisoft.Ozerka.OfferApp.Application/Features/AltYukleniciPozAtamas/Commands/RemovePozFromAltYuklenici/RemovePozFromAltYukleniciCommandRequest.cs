using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Commands.RemovePozFromAltYuklenici
{
    public class RemovePozFromAltYukleniciCommandRequest : IRequest<RemovePozFromAltYukleniciCommandResponse>
    {
        public long AltYukleniciPozAtamaId { get; set; }
    }
}
