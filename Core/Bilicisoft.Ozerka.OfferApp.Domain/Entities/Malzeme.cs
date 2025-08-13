using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Malzeme : BaseEntity
    {
        public long KategoriId { get; set; }
        public long? SirketId { get; set; } // New nullable property for company association
        public string Ad { get; set; }
        public string Kod { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public string? Marka { get; set; }
        public string? Mensei { get; set; }
        public string? Uzunluk { get; set; }
        public string? Agirlik { get; set; }
        public string? Yukseklik { get; set; }
        public string? Genislik { get; set; }
        public bool IsFavori { get; set; } = false;
        public string MalzemeAndKategoriText { get; set; } = "";
        public Kategori Kategori { get; set; }
        public Sirket? Sirket { get; set; } // New navigation property to Sirket
        public ICollection<DepoMalzemeStok> DepoMalzemeStoks { get; set; }
        public ICollection<TalepMalzeme> TalepMalzemes { get; set; }
    }
}