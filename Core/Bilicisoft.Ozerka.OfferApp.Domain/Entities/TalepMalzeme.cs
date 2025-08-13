using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TalepMalzeme : BaseEntity
    {
        public long? AltTalepId { get; set; }
        public long TalepId { get; set; }
        public long MalzemeId { get; set; }
        public long? UserId { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string Aciklama { get; set; } = "";
        public double Miktar { get; set; } // float tı => double yapacağım.
        public EnumBirim EnumBirim { get; set; }
        public EnumMalzemeDurum EnumMalzemeDurum { get; set; }
        public User? User { get; set; }
        public Talep Talep { get; set; }
        public Malzeme Malzeme { get; set; }
        public ICollection<TalepMalzemeDetay>? TalepMalzemeDetays { get; set; }
    }
}
