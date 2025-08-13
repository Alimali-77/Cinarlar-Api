using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.DigerGiders.Commands.UpdateDigerGider
{
    public class UpdateDigerGiderCommandRequest : IRequest<UpdateDigerGiderCommandResponse>
    {
        public long Id { get; set; }
        public long YaklasikMaliyetId { get; set; }
        public EnumGiderTuru EnumGiderTuru { get; set; }
        public string GiderAdi { get; set; }
        public string GiderKodu { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public decimal Adet { get; set; }
        public decimal BirimFiyat { get; set; }
        public int Sure { get; set; }
    }
}