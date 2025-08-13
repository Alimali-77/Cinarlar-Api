using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class DepoMalzemeStok : BaseEntity
    {
        public long MalzemeId { get; set; }
        public long DepoId { get; set; }
        //public long KategoriId { get; set; }
        public EnumStokTip EnumStokTip { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public string Ad { get; set; }
        public string? Aciklama { get; set; }
        public double Miktar { get; set; }
        public int MiktarTur { get; set; } = 0; // Şimdilik ToDo
        public Malzeme Malzeme { get; set; }
        public Depo Depo { get; set; }
        //public Kategori Kategori { get; set; }
        public ICollection<DepoMalzemeStokDetay> DepoMalzemeStokDetays { get; set; }
    }
}
