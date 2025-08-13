using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.SiparisTalepTeklifs
{
    public class SiparisTalepTeklifCreateOrUpdateModel
    {
        public long Id { get; set; }
        public long TalepTeklifId { get; set; }
        public long TalepId { get; set; } // Bunu bağlama sorgu için dursun !
        public EnumSiparisDurum EnumSiparisDurum { get; set; }
        public string IrsaliyeNo { get; set; }
        public DateTime IrsaliyeTarih { get; set; }
        public DateTime? FaturaTarih { get; set; }
        public int VadeGun { get; set; }
        public string FaturaNo { get; set; }
        public string Aciklama { get; set; } = "";
    }

    public class SiparisTalepTeklifListDTO
    {
        public string? TtNo { get; set; }
        public string? TttNo { get; set; }
        public string No { get; set; }
        public EnumTalepTip EnumTalepTip { get; set; }
        public string? TedarikciAd { get; set; }
        public string? SantiyeAd { get; set; }
        public string? DepoAd { get; set; }
        public long Id { get; set; }
        public long TalepTeklifId { get; set; }
        public EnumSiparisDurum EnumSiparisDurum { get; set; }
        public string IrsaliyeNo { get; set; }
        public string? FaturaNo { get; set; }
        public DateTime IrsaliyeTarih { get; set; }
        public DateTime? FaturaTarih { get; set; }
        public int VadeGun { get; set; }
        public string Ad { get; set; }
        public string EnumSiparisDurumAd { get { return BaseEnum.GetEnumSiparisDurumName(EnumSiparisDurum); } }
    }

    public class SiparisTalepTeklifKontrolListDTO
    {
        public double ToplamFiyat { get; set; }
        public double ToplamFiyatKdv { get; set; }
        public long TalepId { get; set; }
        public string Ad { get; set; }
        public float ToplamTutar { get; set; }
        public float ToplamTutarKdv { get; set; }
        public string TedarikciAd { get; set; }
        public string? SantiyeAd { get; set; }
        public string? DepoAd { get; set; }
        public long Id { get; set; }
        public long TalepTeklifId { get; set; }
        public string IrsaliyeNo { get; set; }
        public string? FaturaNo { get; set; }
        public string TalepTeklifNo { get; set; }
        public DateTime? FaturaTarih { get; set; }
        public int VadeGun { get; set; }
        public EnumSiparisDurum EnumSiparisDurum { get; set; }
        public string EnumSiparisDurumAd { get { return BaseEnum.GetEnumSiparisDurumName(EnumSiparisDurum); } }
        public List<SiparisTalepTeklifKontrolDokumanListDTO> Dokumans { get; set; }
        public List<SiparisTalepTeklifKontrolMalzemeListDTO> Malzemes { get; set; }
    }

    public class SiparisTalepTeklifKontrolDokumanListDTO
    {
        public bool IsIrsaliye { get; set; }
        public bool IsFatura { get; set; }
        public string Path { get; set; }
        public string Ad { get; set; }
    }

    public class SiparisTalepTeklifKontrolMalzemeListDTO
    {
        public double Kdv { get; set; }
        public double Miktar { get; set; }
        public double BirimFiyat { get; set; }
        public EnumParaBirim EnumParaBirim { get; set; }
        public double Deger { get; set; }
    }
}
