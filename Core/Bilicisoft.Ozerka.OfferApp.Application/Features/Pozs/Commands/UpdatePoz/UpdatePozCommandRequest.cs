using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Commands.UpdatePoz
{
    public class UpdatePozCommandRequest : IRequest<UpdatePozCommandResponse>
    {
        public long Id { get; set; }
        public long PozKitabiId { get; set; }
        public long? IsGrubuId { get; set; } // Updated
        public string PozNo { get; set; } = "";
        public string Tanimi { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public decimal BirimFiyat { get; set; }
        public DateTime BirimFiyatTarihi { get; set; }
    }
}