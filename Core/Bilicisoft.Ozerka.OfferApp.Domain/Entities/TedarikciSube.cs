using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TedarikciSube : BaseEntity
    {
        public long TedarikciId { get; set; }
        public string Ad { get; set; }
        public string Ulke { get; set; }
        public string Sehir { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string? Faks { get; set; }
        public Tedarikci Tedarikci { get; set; }
        public ICollection<TedarikciKisi> TedarikciKisis { get; set; }
    }
}
