using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class UserNot : BaseEntity
    {
        public long UserId { get; set; }
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public int Ay { get; set; }
        public System.DateTime? Tarih { get; set; }
        public System.DateTime? SonTarih { get; set; }
        public string Etiket { get; set; } = "";
        public User User { get; set; }
    }
}
