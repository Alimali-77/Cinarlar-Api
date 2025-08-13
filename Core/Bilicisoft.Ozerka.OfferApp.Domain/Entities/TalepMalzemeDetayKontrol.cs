using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TalepMalzemeDetayKontrol : BaseEntity
    {
        public long TalepMalzemeDetayId { get; set; }
        public long SiparisId { get; set; } // Bağlamadım !
        public double MevcutDeger { get; set; }
        public double YeniDeger { get; set; }
        public TalepMalzemeDetay TalepMalzemeDetay { get; set; }
    }
}
