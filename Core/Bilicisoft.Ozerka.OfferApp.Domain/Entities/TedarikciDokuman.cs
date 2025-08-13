using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TedarikciDokuman : BaseEntity
    {
        public long TedarikciId { get; set; }
        public long? DokumanId { get; set; }
        public string Ad { get; set; }
        public string Path { get; set; } = "";
        public string Etikets { get; set; } = "[]";
        public string Aciklama { get; set; }
        public string? Yetkilis { get; set; }
        public bool IsTum { get; set; } = true;
        public Tedarikci Tedarikci { get; set; }
        public Dokuman? Dokuman { get; set; }
    }
}
