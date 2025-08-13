// src\Core\Bilicisoft.Ozerka.OfferApp.Application\DTOs\PozMetrajs\PozMetrajDTO.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using System;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs
{
    public class PozMetrajCreateModel
    {
        // NEW: PozMetraj type
        public EnumPozMetrajTuru EnumPozMetrajTuru { get; set; } = EnumPozMetrajTuru.YaklasikMaliyet;

        // UPDATED: Made nullable
        public long? YaklasikMaliyetId { get; set; }

        // NEW: AltYukleniciSozlesme support
        public long? AltYukleniciSozlesmeId { get; set; }

        public long? PozId { get; set; }
        public long? IsGrubuId { get; set; }
        public string PozNo { get; set; } = "";
        public string ImalatinCinsi { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public bool IsElleGiris { get; set; }
        public string Mahal { get; set; } = "";

        // Teknik Ofis fields
        public decimal? IscilikNakliyeMontaj { get; set; }
        public decimal? Malzeme { get; set; }
    }

    public class PozMetrajUpdateModel : PozMetrajCreateModel
    {
        public long Id { get; set; }
        public decimal? SecilenFiyat { get; set; }

        // Include Satinalma fields for updates
        public decimal? SatinalmaIscilik { get; set; }
        public decimal? SatinalmaNakliye { get; set; }
        public decimal? SatinalmaMontaj { get; set; }
        public decimal? SatinalmaToplamFiyat { get; set; }
    }

    public class PozMetrajVM
    {
        public long Id { get; set; }

        // NEW: PozMetraj type information
        public EnumPozMetrajTuru EnumPozMetrajTuru { get; set; }
        public string EnumPozMetrajTuruAd { get; set; } = "";

        // UPDATED: Made nullable
        public long? YaklasikMaliyetId { get; set; }

        // NEW: AltYukleniciSozlesme support
        public long? AltYukleniciSozlesmeId { get; set; }
        public string AltYukleniciSozlesmeNumarasi { get; set; } = "";
        public string TedarikciAd { get; set; } = "";

        public long? PozId { get; set; }
        public long? IsGrubuId { get; set; }
        public string IsGrubuAd { get; set; } = "";
        public string IsGrubuFullPath { get; set; } = "";
        public string PozNo { get; set; } = "";
        public string ImalatinCinsi { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public string EnumBirimAd { get; set; } = "";
        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public bool IsElleGiris { get; set; }

        // Existing Satinalma fields
        public decimal? SatinalmaIscilik { get; set; }
        public decimal? SatinalmaNakliye { get; set; }
        public decimal? SatinalmaMontaj { get; set; }
        public decimal? SatinalmaToplamFiyat { get; set; }

        // Teknik Ofis fields
        public decimal? IscilikNakliyeMontaj { get; set; }
        public decimal? Malzeme { get; set; }

        public decimal? SecilenFiyat { get; set; }

        // UPDATED: Separate cost calculations - NO COMBINING!
        public decimal? ToplamYaklasikMaliyet { get; set; } // miktar * birimFiyat - NO contractor profit
        public decimal? ToplamHamMaliyet { get; set; } // miktar * (iscilikNakliyeMontaj + malzeme) - NO contractor profit
        public decimal? MuteahhitKari { get; set; } // contractor profit on HAM MALIYET
        public decimal? ToplamHamMaliyetWithKar { get; set; } // ToplamHamMaliyet + MuteahhitKari

        // REMOVED: ToplamTutar - NO MORE COMBINING!

        public string Mahal { get; set; } = "";
        public long? TalepId { get; set; }
        public bool IsSatinalmaGonderildi { get; set; }

        // NEW: Helper properties
        public bool IsYaklasikMaliyet => EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet;
        public bool IsAltYukleniciSozlesme => EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme;

        public long GetParentId()
        {
            return EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet
                ? (YaklasikMaliyetId ?? 0)
                : (AltYukleniciSozlesmeId ?? 0);
        }
    }

    public class PozMetrajFilterModel
    {
        // NEW: PozMetraj type filter
        public EnumPozMetrajTuru? EnumPozMetrajTuru { get; set; }

        // UPDATED: Made nullable for flexible filtering
        public long? YaklasikMaliyetId { get; set; }

        // NEW: AltYukleniciSozlesme filter
        public long? AltYukleniciSozlesmeId { get; set; }

        public long? IsGrubuId { get; set; }
        public bool IncludeChildGroups { get; set; } = false;
        public string Mahal { get; set; } = "";
        public bool? IsSatinalmaGonderildi { get; set; }
    }

    public class PozMetrajSatinalmaVM
    {
        public long PozMetrajId { get; set; }

        // NEW: Type information for Satinalma
        public EnumPozMetrajTuru EnumPozMetrajTuru { get; set; }
        public string EnumPozMetrajTuruAd { get; set; } = "";

        public string PozNo { get; set; } = "";
        public string ImalatinCinsi { get; set; } = "";
        public string Mahal { get; set; } = "";
        public long? IsGrubuId { get; set; }
        public string IsGrubuAd { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public string EnumBirimAd { get; set; } = "";
        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public long? TalepId { get; set; }

        // Include Teknik Ofis fields in Satinalma view
        public decimal? IscilikNakliyeMontaj { get; set; }
        public decimal? Malzeme { get; set; }
    }

    public class PozMetrajTalepVM
    {
        public long PozMetrajId { get; set; }
        public long TalepId { get; set; }
        public string TalepNo { get; set; } = "";
        public long TalepMalzemeId { get; set; }
        public decimal SatinalmaIscilik { get; set; }
        public decimal SatinalmaNakliye { get; set; }
        public decimal SatinalmaMontaj { get; set; }
        public decimal SatinalmaToplamFiyat { get; set; }

        // Include Teknik Ofis fields
        public decimal? IscilikNakliyeMontaj { get; set; }
        public decimal? Malzeme { get; set; }
    }

    public class TeknikOfisCostSummaryVM
    {
        public decimal ToplamIscilikNakliyeMontaj { get; set; }
        public decimal ToplamMalzeme { get; set; }
        public decimal ToplamTeknikOfisMaliyet { get; set; }
        public decimal ToplamYaklasikMaliyet { get; set; } // Sum of all miktar * birimFiyat
        public decimal ToplamHamMaliyet { get; set; } // Sum of all miktar * (iscilik + malzeme)
        public decimal ToplamMuteahhitKari { get; set; } // Contractor profit on HAM MALIYET
        public decimal ToplamHamMaliyetWithKar { get; set; } // HamMaliyet + MuteahhitKari
        public int PozSayisi { get; set; }
    }

    public class IsGrubuMaliyetOzetVM
    {
        public long IsGrubuId { get; set; }
        public string IsGrubuAd { get; set; } = "";
        public string IsGrubuFullPath { get; set; } = "";
        public int PozSayisi { get; set; }
        public decimal ToplamMaliyet { get; set; }
        public decimal Yuzde { get; set; }
    }

    public class IsGrubuPursantajVM
    {
        public long IsGrubuId { get; set; }
        public string IsGrubuAd { get; set; } = "";
        public string IsGrubuFullPath { get; set; } = "";
        public decimal Yuzde { get; set; }
        public decimal Tutar { get; set; }
    }

    // Request model for copying YaklasikMaliyet to HamMaliyet
    public class CopyYaklasikMaliyetToHamMaliyetRequest
    {
        public List<long> PozMetrajIds { get; set; } = new List<long>();
    }

    public class CopyYaklasikMaliyetToHamMaliyetResponse
    {
        public bool IsSuccess { get; set; }
        public int UpdatedCount { get; set; }
        public string ErrorMessage { get; set; } = "";
        public List<PozMetrajVM> UpdatedPozMetrajlar { get; set; } = new List<PozMetrajVM>();
    }

    public class PozMetrajExcelImportRequest
    {
        // NEW: Support both parent types
        public EnumPozMetrajTuru EnumPozMetrajTuru { get; set; } = EnumPozMetrajTuru.YaklasikMaliyet;
        public long? YaklasikMaliyetId { get; set; }
        public long? AltYukleniciSozlesmeId { get; set; }
        public long IsGrubuId { get; set; }
        public Microsoft.AspNetCore.Http.IFormFile ExcelFile { get; set; }
    }

    public class PozMetrajExcelImportResponse
    {
        public bool IsSuccess { get; set; }
        public int TotalRows { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public List<PozMetrajImportResult> Results { get; set; } = new();
        public List<string> GeneralErrors { get; set; } = new();
        public string ErrorMessage { get; set; } = "";
    }

    public class PozMetrajImportResult
    {
        public int RowNumber { get; set; }
        public bool IsSuccess { get; set; }
        public long? PozMetrajId { get; set; }
        public string PozNo { get; set; } = "";
        public string ImalatinCinsi { get; set; } = "";
        public string ErrorMessage { get; set; } = "";
        public List<string> ValidationErrors { get; set; } = new();
    }

    public class PozMetrajExcelRowData
    {
        public int RowNumber { get; set; }
        public string PozNo { get; set; } = "";
        public string ImalatinCinsi { get; set; } = "";
        public string Birim { get; set; } = "";
        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public string Mahal { get; set; } = "";
        public decimal? IscilikNakliyeMontaj { get; set; }
        public decimal? Malzeme { get; set; }
    }

    public class ExcelTemplateResponse
    {
        public byte[] FileContent { get; set; }
        public string FileName { get; set; }
        public string ContentType { get; set; }
    }
}