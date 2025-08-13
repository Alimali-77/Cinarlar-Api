using Bilicisoft.Ozerka.OfferApp.Application.DTOs.ParaBirims;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs
{
    public class TalepTeklifListVM
    {
        public string TalepTeklifNo { get; set; }
        public List<TalepTeklifMalzemeDetayListVM> Malzemes { get; set; }
        public long TedarikciId { get; set; }
        public long Id { get; set; }
        public double ToplamFiyat { get; set; }
        public double ToplamFiyatKdv { get; set; }
        public DateTime Tarih { get; set; }
        public string? Path { get; set; }
        public DateTime TeslimTarih { get; set; }
        public bool IsNakliye { get; set; }
        public string TedarikciAd { get; set; }
    }

    public class TalepTeklifMalzemeDetayListVM
    {
        public double Kdv { get; set; }
        public double Miktar { get; set; }
        public double BirimFiyat { get; set; }
        public EnumParaBirim EnumParaBirim { get; set; }
    }

    public class TalepTeklifCreateModel
    {
        public long TedarikciId { get; set; }
        public long TalepId { get; set; }
        public bool IsNakliye { get; set; }
        public DateTime TeslimTarih { get; set; }
        public List<TalepTeklifMalzemeListVM> TalepMalzemes { get; set; }
    }

    public class TalepTeklifSingleVM
    {
        // Existing properties
        public DateTime Tarih { get; set; }
        public DateTime SonTarih { get; set; }
        public string TedarikciAd { get; set; }
        public string SirketAd { get; set; }
        public string SirketAdres { get; set; }
        public string SirketVergiNo { get; set; }
        public string SirketVergiDaire { get; set; }
        public string TeslimatAdres { get; set; }
        public string TeslimatTelefon { get; set; }
        public string TeslimatYer { get; set; }
        public long TedarikciId { get; set; }
        public long TalepId { get; set; }
        public bool IsNakliye { get; set; }
        public DateTime TeslimTarih { get; set; }

        // New properties for santiye details
        public string SantiyeAd { get; set; }
        public string SantiyeAdres { get; set; }

        public List<TalepTeklifMalzemeListVM> TalepMalzemes { get; set; }
        public List<TalepTeklifDokumanListVM> TalepDokumans { get; set; }
    }

    public class TalepTeklifDokumanListVM
    {
        public string Path { get; set; }
        public string Ad { get; set; }
    }

    public class TalepTeklifMalzemeListVM
    {
        public string? TextBirimFiyat { get; set; }
        public long TalepMalzemeId { get; set; }
        //public long TedarikciId { get; set; }
        public long? UstTalepId { get; set; } // Öylesine !
        //public long TalepId { get; set; }
        public long TalepTeklifId { get; set; }
        public string Ad { get; set; }
        public string Aciklama { get; set; }
        public string AciklamaTedarikci { get; set; } = "";
        public string Marka { get; set; } = "";
        public double Miktar { get; set; }
        public float Kdv { get; set; } = 0;
        public EnumKdv EnumKdv { get; set; }
        public float BirimFiyat { get; set; }
        public float ToplamFiyat { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public EnumOdemeSekli EnumOdemeSekli { get; set; }
        public EnumVade EnumVade { get; set; }
        public string EnumVadeAd { get { return BaseEnum.GetEnumVadeName(EnumVade); } }
        public EnumParaBirim EnumParaBirim { get; set; }
    }

    public class TalepTeklifKarsilastirmaVM
    {
        public string Tarih { get; set; }
        public List<ParaBirimListVM> ParaBirims { get; set; }
        public List<TalepTeklifKarsilastirmaTalepGiderVM> TalepTedarikciGiders { get; set; }
        public List<TalepTeklifKarsilastirmaTalepGiderVM> TalepGiders { get; set; }
        public List<TalepTeklifKarsilastirmaTedarikciMalzemeVM> UygunFiyats { get; set; }
        public List<TalepTeklifKarsilastirmaTedarikciVM> Tedarikcis { get; set; }
        public List<TalepTeklifKarsilastirmaMalzemeVM> Malzemes { get; set; }
    }

    public class TalepTeklifKarsilastirmaMalzemeVM
    {
        public double BirimFiyatDoviz { get; set; }
        public double TutarDoviz { get; set; }
        public string EnumParaBirimAd { get; set; }
        public EnumParaBirim EnumParaBirim { get; set; }
        public long Id { get; set; }
        public string MalzemeAd { get; set; }
        public string Aciklama { get; set; }
        public double Miktar { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public double Tutar { get; set; }
        public double BirimFiyat { get; set; }
        public double Kdv { get; set; }
    }

    public class TalepTeklifKarsilastirmaTedarikciVM
    {
        public string Tarih { get; set; }
        public long TalepTeklifId { get; set; }
        public string TalepTeklifNo { get; set; }
        public long TedarikciId { get; set; }
        public string TedarikciAd { get; set; }
        public bool IsNakliye { get; set; }
        public List<TalepTeklifKarsilastirmaTedarikciMalzemeVM> Malzemes { get; set; }
    }

    public class TalepTeklifKarsilastirmaTedarikciMalzemeVM
    {
        public string EnumParaBirimAd { get; set; }
        public EnumParaBirim EnumParaBirim { get; set; }
        public double Miktar { get; set; }
        public long TalepTeklifMalzemeDetayId { get; set; }
        public long Id { get; set; }
        public double BirimFiyat { get; set; }
        public double BirimFiyatDoviz { get; set; }
        public double Tutar { get; set; }
        public double TutarDoviz { get; set; }
        public EnumVade Vade { get; set; }
        public string EnumVadeAd { get { return BaseEnum.GetEnumVadeName(Vade); } }
        public double Kdv { get; set; }
        public bool IsSelect { get; set; }
    }

    public class TalepTeklifKarsilastirmaTalepGiderVM
    {
        public long Id { get; set; }
        public long? TedarikciId { get; set; }
        public long? TalepTeklifId { get; set; }
        public EnumGider EnumGider { get; set; }
        public string Ad { get; set; }
        public float Tutar { get; set; }
    }

    public class TalepTeklifKarsilastirmaDetayVM
    {
        public string TalepTeklifNo { get; set; }
        public string TedarikciAd { get; set; }
        public TalepTeklifKarsilastirmaDetayMalzemeVM? Malzeme { get; set; }
    }

    public class TalepTeklifKarsilastirmaDetayMalzemeVM
    {
        public double Miktar { get; set; }
        public double BirimFiyat { get; set; }
        public EnumParaBirim EnumParaBirim { get; set; }
        public bool IsSelect { get; set; }
        public double Tutar { get; set; }
        public string Ad { get; set; }
        public string Marka { get; set; }
        public string Aciklama { get; set; }
        public double Kdv { get; set; }
        public EnumOdemeSekli EnumOdemeSekli { get; set; }
        public string EnumOdemeSekliAd { get { return BaseEnum.GetEnumOdemeSekliName(EnumOdemeSekli); } }
        public EnumVade EnumVade { get; set; }
        public string EnumVadeAd { get { return BaseEnum.GetEnumVadeName(EnumVade); } }
    }

    public class TalepTeklifSelectVM
    {
        public long Id { get; set; }
        public string TedarikciAd { get; set; }
        public string TedarikciAdres { get; set; }
        public string TalepNo { get; set; }
    }

    public class TalepTeklifSelectResultVM
    {
        public string TedarikciEmail { get; set; }
        public string TalepAd { get; set; }
        public string TalepTeklifNo { get; set; }
        public string TedarikciAd { get; set; }

    }

    public class TalepTeklifSantiyeKontrolVM
    {
        public EnumTalepTip EnumTalepTip { get; set; }
        public long TalepId { get; set; }
        public string? SirketAd { get; set; }
        public string? SirketAdres { get; set; }
        public string? SirketTelefon { get; set; }
        public string? SirketEmail { get; set; }
        public string? SirketVergiNo { get; set; }
        public string? TedarikciAd { get; set; }
        public string? TedarikciAdres { get; set; }
        public string? TedarikciTelefon { get; set; }
        public string? TedarikciEmail { get; set; }
        public string? TedarikciKisaltma { get; set; }
        public string? TalepTeklifNo { get; set; }
        public string? Tarih { get; set; }
        public List<TalepTeklifSantiyeKontrolMalzemeVM>? Malzemes { get; set; }
        public TalepTeklifSantiyeKontrolDepoSantiyeVM? SantiyeDepo { get; set; }
    }

    public class TalepTeklifSantiyeKontrolDepoSantiyeVM
    {
        public string? SantiyeAd { get; set; }
        public string? SantiyeAdres { get; set; }
        public string? DepoAd { get; set; }
        public string? DepoAdres { get; set; }
    }
    public class TalepTeklifSantiyeKontrolMalzemeVM
    {
        public string TalepMalzemeDetayDurumAd { get { return BaseEnum.GetEnumTalepMalzemeDetayDurumName(EnumTalepMalzemeDetayDurum); } }
        public long Id { get; set; }
        public string? MalzemeAd { get; set; }
        public string? MalzemeAciklama { get; set; }
        public double MalzemeMiktar { get; set; }
        public double MalzemeGelenMiktar { get; set; }
        public double TempMalzemeGelenMiktar { get; set; }
        public string MalzemeBirimAd { get; set; }
        //public string TalepMalzemeDetayDurumAd { get; set; }
        public EnumTalepMalzemeDetayDurum EnumTalepMalzemeDetayDurum { get; set; }
    }

    public class TalepTeklifCheckVM
    {
        public string? TeslimatYer { get; set; }
        public string? TeslimatTelefon { get; set; }
        public string? TeslimatAdres { get; set; }
        public bool IsNakliye { get; set; }
        public EnumOdemeSekli EnumOdemeSekli { get; set; }
        public EnumVade EnumVade { get; set; }
        public string? SirketAd { get; set; }
        public string? SirketAdres { get; set; }
        public string? SirketTelefon { get; set; }
        public string? SirketEmail { get; set; }
        public string? SirketVergiNo { get; set; }
        public string? SirketVergiDaire { get; set; }
        public string? YetkiliAdSoyad { get; set; }
        public string? TedarikciAd { get; set; }
        public string? TedarikciAdres { get; set; }
        public string? TedarikciTelefon { get; set; }
        public string? TedarikciEmail { get; set; }
        public string? TedarikciKisaltma { get; set; }
        public string? TalepTeklifNo { get; set; }
        public string? Tarih { get; set; }
        public string? TeslimTarih { get; set; }
        public List<TalepTeklifCheckMalzemeVM>? Malzemes { get; set; }
        public List<TalepTeklifCheckDigerGiderVM>? DigerGiders { get; set; }
        public List<string>? TalepNots { get; set; }
        public string EnumOdemeSekliAd { get { return BaseEnum.GetEnumOdemeSekliName(EnumOdemeSekli); } }
        public string EnumVadeAd { get { return BaseEnum.GetEnumVadeName(EnumVade); } }
    }

    public class TalepTeklifCheckMalzemeVM
    {
        public string? EnumParaBirimAd { get; set; }
        public EnumParaBirim EnumParaBirim { get; set; }
        public string? BirimAd { get; set; }
        public string? MalzemeAd { get; set; }
        public string? MalzemeAciklama { get; set; }
        public double MalzemeBirimFiyat { get; set; }
        public double TempMalzemeBirimFiyat { get; set; }
        public double MalzemeMiktar { get; set; }
        public double MalzemeKdv { get; set; }
        public double ToplamTutar { get; set; }
    }

    public class TalepTeklifCheckDigerGiderVM
    {
        public string Ad { get; set; }
        public float Tutar { get; set; }
    }

    public class TalepTeklifByTedarikciVM
    {
        public long Id { get; set; }
        public bool IsTeklif { get; set; }
        public string TalepTeklifNo { get; set; }
        public string SantiyeAd { get; set; }
        public EnumTalepDurum EnumTalepDurum { get; set; }
        public string EnumTalepDurumAd { get { return BaseEnum.GetEnumTalepDurumName(EnumTalepDurum); } }
        public DateTime Tarih { get; set; }
    }

    public class TalepTeklifsByTedarikciVM
    {
        public string TalepTeklifNo { get; set; }
        public string FaturaNo { get; set; }
        public DateTime? Tarih { get; set; }
        //public int VadeGun { get; set; }
        public DateTime EklemeTarih { get; set; }
        public string Path { get; set; }
    }

    public class TalepTekliByIdfDokumansListVM
    {
        public DateTime EklemeTarih { get; set; }
        public string? Yukleyen { get; set; }
        public long Id { get; set; }
        public string Ad { get; set; }
        public long TalepTeklifId { get; set; }
        public long DokumanId { get; set; }
        public string Path { get; set; }
        public bool IsIrsaliye { get; set; }
        public bool IsFatura { get; set; }
        public long? SiparisId { get; set; }
    }
}
