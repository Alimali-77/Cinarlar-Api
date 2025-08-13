
// File: Bilicisoft.Ozerka.OfferApp.Application/DTOs/Tedarikcis/TedarikciDTOs.cs
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TedarikciKisis;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Tedarikcis
{
    public class TedarikciDetailVM
    {
        public string Telefon { get; set; }
        public string? VergiNumara { get; set; }
        public string Email { get; set; }
        public string TeklifSayi { get; set; } = "0";
        public string SiparisSayi { get; set; } = "0";
        public string SonSiparisDurum { get; set; } = "-";
        public List<TedarikciKisiListVM> Kisis { get; set; }
        // New: Associated Sirkets
        public List<SirketBriefVM> AssociatedSirkets { get; set; } = new List<SirketBriefVM>();
    }

    // Brief company info for tedarikci relationships
    public class SirketBriefVM
    {
        public long SirketId { get; set; }
        public string SirketAd { get; set; }
        public bool IsPrimary { get; set; }
    }

    public class TedarikciUpdateModel : TedarikciCreateModel
    {
        public long Id { get; set; }
    }

    public class TedarikciCreateModel
    {
        public string Unvan { get; set; }
        public string Ad { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adres { get; set; }
        public string MerkezIl { get; set; }
        public string? VergiDaire { get; set; }
        public string? VergiNumara { get; set; }
        public string? Aciklama { get; set; }
        public string? Iban { get; set; }
        // New: Initial Sirket associations (optional)
        public List<long>? SirketIds { get; set; }
    }

    public class TedarikciSingleVM
    {
        public long Id { get; set; }
        public string Unvan { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adres { get; set; }
        public string MerkezIl { get; set; }
        public string? VergiDaire { get; set; }
        public string? VergiNumara { get; set; }
        public string? Aciklama { get; set; }
        public string? Iban { get; set; }
        public TedarikciSingleDashboardVM? TalepTeklifDashboard { get; set; }
        // New: Associated Sirkets
        public List<SirketBriefVM> AssociatedSirkets { get; set; } = new List<SirketBriefVM>();
    }

    public class TedarikciSingleDashboardVM
    {
        public int TeklifSayi { get; set; }
        public int SiparisSayi { get; set; }
        public double TeklifSiparisOran { get; set; }
    }

    public class TedarikciListVM
    {
        public string Email { get; set; }
        public long Id { get; set; }
        public string Ad { get; set; }
        public List<KategoriByTedarikciListVM> Kategoris { get; set; }
        public string Kod { get; set; }
        public string Adres { get; set; }
        public string MerkezIl { get; set; }
        public string Puan { get; set; }
        public DateTime? GuncellemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
        // New: Count of associated companies
        public int SirketCount { get; set; }
    }

    public class TedarikciTalepListVM : TedarikciListVM
    {
        public bool IsSelect { get; set; }
    }

    public class KategoriByTedarikciListVM
    {
        public long Id { get; set; }
        public string Ad { get; set; }
    }

    public class TalepTedarikciListVM
    {
        public long Id { get; set; }
        public string Ad { get; set; }
        public string Email { get; set; }
        public string TedarikciGuid { get; set; }
    }
}