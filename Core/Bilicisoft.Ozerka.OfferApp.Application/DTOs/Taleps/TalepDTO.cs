using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Taleps
{
    public class TalepCreateModel
    {
        public EnumTalepTip EnumTalepTip { get; set; }
        public long SantiyeId { get; set; } // Talep yapan şantiye
        public long? SirketId { get; set; } // Fatura Bilgileri
        public long? DepoId { get; set; } // Teslimat Bilgileri
        public string No { get; set; }
        public string Ad { get; set; }
        public string Aciklama { get; set; }
        public string? TeslimatYer { get; set; } = "";
        public string? TeslimatAdres { get; set; } = "";
        public DateTime Tarih { get; set; }
        public DateTime SonTarih { get; set; }
        public bool IsSms { get; set; } = false;
        public bool IsMail { get; set; } = false;
        public EnumTalepDurum EnumTalepDurum { get; set; } = EnumTalepDurum.Taslak;
    }

    public class TalepUpdateModel : TalepCreateModel
    {
        public long Id { get; set; }
    }

    public class TalepSingleVM : TalepUpdateModel
    {
        public List<TalepMalzemeSingleVM> TalepMalzemes { get; set; }
    }

    public class TalepFilterSingleVM
    {
        public long? UstTalepId { get; set; }
        public long Id { get; set; }
        public long DepoId { get; set; }
        public string No { get; set; }
        public string Ad { get; set; }
        public string SantiyeAd { get; set; }
        public string DepoAd { get; set; }
        public string TalepEdenPersonel { get; set; }
        public System.DateTime Tarih { get; set; } // string di
        public System.DateTime SonTarih { get; set; } // string di
        public System.DateTime? TeklifTarih { get; set; } // string di
        public System.DateTime? TeklifSonTarih { get; set; } // string di
        public string? TeslimatYer { get; set; }
        public string? TeslimatAdres { get; set; }
        public string? TeslimatTelefon { get; set; }
        public long? SirketId { get; set; }
        public EnumTalepDurum EnumTalepDurum { get; set; }
        public string EnumTalepDurumAd { get { return BaseEnum.GetEnumTalepDurumName(EnumTalepDurum); } }
        public List<TalepMalzemeListVM>? TalepMalzemes { get; set; }
        public bool IsAltTalep { get; set; }
    }

    public class TalepFilterListVM
    {
        public EnumTalepTip EnumTalepTip { get; set; }
        public float TedarikciSayi { get; set; }
        public float GelenTeklif { get; set; }
        public long Id { get; set; }
        public string No { get; set; }
        public string TalepNo { get; set; }
        public string Ad { get; set; }
        public string SantiyeAd { get; set; }
        public string DepoAd { get; set; }
        public string TalepEdenPersonel { get; set; }
        public DateTime Tarih { get; set; }
        public DateTime SonTarih { get; set; }
        public EnumTalepDurum EnumTalepDurum { get; set; }
        public string EnumTalepDurumAd { get { return BaseEnum.GetEnumTalepDurumName(EnumTalepDurum); } }
        public List<TalepFilterAltTalepListVM>? AltTaleps { get; set; }
    }

    public class TalepFilterAltTalepListVM
    {
        public string TalepNo { get; set; }
        public EnumTalepDurum EnumTalepDurum { get; set; }
        public string EnumTalepDurumAd { get { return BaseEnum.GetEnumTalepDurumName(EnumTalepDurum); } }
    }

    public class TalepTeklifUpdateModel
    {
        public System.DateTime TeklifTarih { get; set; }
        public System.DateTime TeklifSonTarih { get; set; }
        public string TeslimatTelefon { get; set; }
        public string TeslimatYer { get; set; }
        public string TeslimatAdres { get; set; }
        public long SirketId { get; set; }
    }

    public class TalepTeklifTedarikciVM
    {
        public string TalepGuid { get; set; }
        public string TedarikciGuid { get; set; }
        public string Email { get; set; }
        public string Ad { get; set; }
    }

    public class TalepsByTalepIdVM
    {
        public string? TttNo { get; set; }
        public string No { get; set; }
        public long Id { get; set; }
        public string Ad { get; set; }
        public DateTime Tarih { get; set; }
        public DateTime SonTarih { get; set; }
        public EnumTalepDurum EnumTalepDurum { get; set; }
        public string EnumTalepDurumAd { get { return BaseEnum.GetEnumTalepDurumName(EnumTalepDurum); } }
        public string SonIslemYapan { get; set; }
        public long TalepTeklifId { get; set; }
        public DateTime EklemeTarih { get; set; }
        public EnumTalepTip EnumTalepTip { get; set; }
    }
    public class TalepsSearchModel
    {
        public string? No { get; set; }
        public long? TeklifNo { get; set; }
        public long? DepoId { get; set; }
        public long? SantiyeId { get; set; }
        public int Durum { get; set; } = 0;
        public string? TalepNo { get; set; }
        public string? Ad { get; set; }
        public string? TalepTeklifNo { get; set; }
        public DateTime? Tarih { get; set; }
        public DateTime? SonTarih { get; set; }
    }
}
