using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TalepMalzemeDetayYorum : BaseEntity
    {
        public long TalepId { get; set; } // Şimdilik Bağlamadım
        public long TalepMalzemeId { get; set; } // Şimdilik Bağlamadım
        public string? Aciklama { get; set; }
        public string? UserName { get; set; }
        //public TalepMalzemeDetay TalepMalzemeDetay { get; set; }
    }
}
