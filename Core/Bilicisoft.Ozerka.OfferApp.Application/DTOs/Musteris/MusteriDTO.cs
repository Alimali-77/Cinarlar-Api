using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Musteris
{
    // DTOs for client management
    public class MusteriCreateModel
    {
        public EnumMusteriTur EnumMusteriTur { get; set; }
        public bool IsTuzel { get; set; }
        public string Unvan { get; set; }
        public string KisaAd { get; set; }
        public string VergiTCNo { get; set; } // Made optional
        public string VergiDairesi { get; set; } // Made optional
        public string WebAdres { get; set; } = "";
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Ulke { get; set; } = "Türkiye";

        // For Turkey - use IDs
        public long? IlId { get; set; }
        public long? IlceId { get; set; }

        // For other countries - use strings
        public string Il { get; set; }
        public string Ilce { get; set; }

        public string Adres { get; set; }
        public bool IsEpostaGonderim { get; set; }
        public bool IsSmsGonderim { get; set; }
        public string GSMSirketi { get; set; } = "";
    }

    public class MusteriUpdateModel : MusteriCreateModel
    {
        public long Id { get; set; }
    }

    public class MusteriListVM
    {
        public long Id { get; set; }
        public string Unvan { get; set; }
        public string KisaAd { get; set; }
        public string VergiTCNo { get; set; }
        public string VergiDairesi { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Ulke { get; set; }

        // Display names (resolved from IDs or direct strings)
        public string IlAd { get; set; }
        public string IlceAd { get; set; }

        public string Adres { get; set; }
        public EnumMusteriTur EnumMusteriTur { get; set; }
        public string EnumMusteriTurAd { get; set; }
        public bool IsTuzel { get; set; }
        public DateTime EklemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }

    public class MusteriDropdownVM
    {
        public long Id { get; set; }
        public string Unvan { get; set; }
    }

    public class MusteriYetkiliKisiCreateModel
    {
        public long MusteriId { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Unvan { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Notlar { get; set; } = "";
        public bool IsAktif { get; set; } = true;
    }

    public class MusteriYetkiliKisiUpdateModel : MusteriYetkiliKisiCreateModel
    {
        public long Id { get; set; }
    }

    public class MusteriYetkiliKisiListVM
    {
        public long Id { get; set; }
        public long MusteriId { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Unvan { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Notlar { get; set; }
        public bool IsAktif { get; set; }
        public DateTime EklemeTarih { get; set; }
    }
}