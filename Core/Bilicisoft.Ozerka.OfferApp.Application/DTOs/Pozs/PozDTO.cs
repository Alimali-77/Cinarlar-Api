using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Pozs
{
    public class PozCreateModel
    {
        public long PozKitabiId { get; set; }
        public long? IsGrubuId { get; set; } // Updated
        public string PozNo { get; set; } = "";
        public string Tanimi { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public decimal BirimFiyat { get; set; }
        public DateTime BirimFiyatTarihi { get; set; }
    }

    public class PozUpdateModel : PozCreateModel
    {
        public long Id { get; set; }
    }

    public class PozListVM
    {
        public long Id { get; set; }
        public long PozKitabiId { get; set; }
        public string PozKitabiAd { get; set; } = "";
        public long? IsGrubuId { get; set; } // Updated
        public string IsGrubuAd { get; set; } = ""; // Updated
        public string IsGrubuFullPath { get; set; } = ""; // Added
        public string PozNo { get; set; } = "";
        public string Tanimi { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public string EnumBirimAd { get; set; } = "";
        public decimal BirimFiyat { get; set; }
        public DateTime BirimFiyatTarihi { get; set; }
        public DateTime EklemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }

    public class PozFilterModel
    {
        public int Page { get; set; } = 1;
        public int Size { get; set; } = 10;
        public long? PozKitabiId { get; set; }
        public long? IsGrubuId { get; set; } // Updated
        public bool IncludeChildGroups { get; set; } = false; // Include child work groups
        public string Query { get; set; } = "";
    }

    public class PozKitabiCreateModel
    {
        public string Ad { get; set; } = "";
        public string Kod { get; set; } = "";
        public int Yil { get; set; }
        public DateTime GecerlilikTarihi { get; set; }
    }

    public class PozKitabiUpdateModel : PozKitabiCreateModel
    {
        public long Id { get; set; }
    }

    public class PozKitabiListVM
    {
        public long Id { get; set; }
        public string Ad { get; set; } = "";
        public string Kod { get; set; } = "";
        public int Yil { get; set; }
        public DateTime GecerlilikTarihi { get; set; }
        public int PozSayisi { get; set; }
        public DateTime EklemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }
}