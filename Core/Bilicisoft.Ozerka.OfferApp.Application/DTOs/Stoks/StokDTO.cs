using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Stoks
{
    public class StokCreateModel
    {
        public long MalzemeId { get; set; }
        public long DepoId { get; set; }
        //public long KategoriId { get; set; } = 0;
        public EnumStokTip EnumStokTip { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public string Ad { get; set; }
        public string? Aciklama { get; set; }
        public float Miktar { get; set; }
        public int MiktarTur { get; set; } = 0; // Şimdilik ToDo
    }

    public class StokDepoListVM
    {
        public long Id { get; set; }
        public long MalzemeId { get; set; }
        public string MalzemeKod { get; set; }
        public string MalzemeAd { get; set; }
        public string KategoriAd { get; set; }
        public string BirimAd { get; set; }
        public double Miktar { get; set; }
        public DateTime? Tarih { get; set; }
    }

    public class TalepMalzemeDepoStokVM
    {
        public EnumBirim EnumBirim { get; set; }
        public string DepoAd { get; set; }
        public string MalzemeAd { get; set; }
        public string MalzemeKod { get; set; }
        public double Miktar { get; set; }
    }
}
