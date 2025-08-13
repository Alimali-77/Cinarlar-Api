using MediatR;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Commands.CreatePoz
{
    public class CreatePozCommandRequest : IRequest<CreatePozCommandResponse>
    {
        public long PozKitabiId { get; set; }
        public long? IsGrubuId { get; set; } // Updated
        public string PozNo { get; set; } = "";
        public string Tanimi { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public decimal BirimFiyat { get; set; }
        public DateTime BirimFiyatTarihi { get; set; }
    }
}