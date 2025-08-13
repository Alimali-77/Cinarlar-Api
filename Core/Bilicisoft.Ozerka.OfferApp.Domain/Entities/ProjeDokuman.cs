
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class ProjeDokuman : BaseEntity
    {
        public long ProjeId { get; set; }
        public long DokumanId { get; set; }
        public EnumProjeDokumanTuru EnumProjeDokumanTuru { get; set; }
        public string KlasorYolu { get; set; } // Folder path within document hierarchy

        // Navigation properties
        public Proje Proje { get; set; }
        public Dokuman Dokuman { get; set; }
    }
}
