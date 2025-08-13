using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class SiparisTalepTeklif : BaseEntity
    {
        public long TalepTeklifId { get; set; }
        public long TalepId { get; set; } = 0; // Bunu bağlama sorgu için dursun !
        public EnumSiparisDurum EnumSiparisDurum { get; set; }
        public string IrsaliyeNo { get; set; }
        public DateTime IrsaliyeTarih { get; set; }
        public string FaturaNo { get; set; } = "";
        public DateTime? FaturaTarih { get; set; } // Yeni
        public int VadeGun { get; set; } = 0; // Yeni
        public string Aciklama { get; set; } = "";
        public TalepTeklif TalepTeklif { get; set; }
    }
}
