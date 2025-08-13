using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TalepDokuman : BaseEntity
    {
        public long TalepId { get; set; }
        public long DokumanId { get; set; }
        public string Ad { get; set; }
        public string Path { get; set; } = "";
        public bool IsFirmaGorsun { get; set; } = false;
        public Talep Talep { get; set; }
        public Dokuman Dokuman { get; set; }
    }
}
