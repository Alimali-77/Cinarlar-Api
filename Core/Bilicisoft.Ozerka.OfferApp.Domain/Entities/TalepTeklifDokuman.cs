using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TalepTeklifDokuman : BaseEntity
    {
        public string Ad { get; set; } = "";
        public long TalepTeklifId { get; set; }
        public long DokumanId { get; set; }
        public string Path { get; set; } = "";
        public bool IsIrsaliye { get; set; } = false;
        public bool IsFatura { get; set; } = false;
        public long? SiparisId { get; set; } // Bağlamadım, sorgu için gerekli !
        public TalepTeklif TalepTeklif { get; set; }
        public Dokuman Dokuman { get; set; }
    }
}
