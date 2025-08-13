using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TedarikciKisi : BaseEntity
    {
        public long TedarikciId { get; set; }
        public long TedarikciSubeId { get; set; }
        public string AdSoyad { get; set; }
        public string Gorev { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public Tedarikci Tedarikci { get; set; }
        public TedarikciSube TedarikciSube { get; set; }
    }
}
