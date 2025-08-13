using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Commands.UpdatePozKitabi
{
    public class UpdatePozKitabiCommandRequest : IRequest<UpdatePozKitabiCommandResponse>
    {
        public long Id { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public int Yil { get; set; }
        public DateTime GecerlilikTarihi { get; set; }
    }
}