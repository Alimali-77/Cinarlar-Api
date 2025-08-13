using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Depo : BaseEntity
    {
        public long UserId { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adres { get; set; }
        public string Aciklama { get; set; }
        public User User { get; set; }
        public ICollection<DepoSirket> DepoSirkets { get; set; }
        public ICollection<DepoMalzemeStok> DepoMalzemeStoks { get; set; }
        public ICollection<Talep>? Taleps { get; set; }
    }
}
