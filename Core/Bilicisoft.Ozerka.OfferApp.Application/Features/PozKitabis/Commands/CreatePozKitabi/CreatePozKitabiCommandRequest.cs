using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Commands.CreatePozKitabi
{
    public class CreatePozKitabiCommandRequest : IRequest<CreatePozKitabiCommandResponse>
    {
        public string Ad { get; set; }
        public string Kod { get; set; }
        public int Yil { get; set; }
        public DateTime GecerlilikTarihi { get; set; }
    }

}