using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TalepGider : BaseEntity
    {
        public long TalepId { get; set; }
        public long? TalepTeklifId { get; set; } // bağlantı yapmadım
        public long? TedarikciId { get; set; } // bağlantı yapmadım
        public EnumGider EnumGider { get; set; }
        public string Aciklama { get; set; }
        public float Tutar { get; set; }
        public Talep Talep { get; set; }
    }
}
