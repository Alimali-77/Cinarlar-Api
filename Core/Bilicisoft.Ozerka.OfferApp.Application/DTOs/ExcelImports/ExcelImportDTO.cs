// src\Core\Bilicisoft.Ozerka.OfferApp.Application\DTOs\ExcelImport\ExcelImportDTO.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.ExcelImport
{
    public class PozMetrajExcelImportRequest
    {
        public long YaklasikMaliyetId { get; set; }
        public long SelectedIsGrubuId { get; set; }
        public IFormFile ExcelFile { get; set; }
    }

    public class PozMetrajExcelRowDTO
    {
        public int RowIndex { get; set; }
        public string PozNo { get; set; } = "";
        public string ImalatinCinsi { get; set; } = "";
        public string Birim { get; set; } = "";
        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public string Mahal { get; set; } = "";
        public decimal? IscilikNakliyeMontaj { get; set; }
        public decimal? Malzeme { get; set; }
    }

    public class PozMetrajExcelValidationResult
    {
        public bool IsValid { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public EnumBirim? ParsedBirim { get; set; }
        public bool IsPozFound { get; set; }
        public long? FoundPozId { get; set; }
    }

    public class ExcelImportResultDTO
    {
        public bool IsSuccess { get; set; }
        public int TotalRows { get; set; }
        public int ValidRows { get; set; }
        public int InvalidRows { get; set; }
        public int SuccessfulImports { get; set; }
        public int FailedImports { get; set; }
        public List<string> Errors { get; set; } = new List<string>();
        public List<PozMetrajExcelRowDTO> ValidatedData { get; set; } = new List<PozMetrajExcelRowDTO>();
        public string Message { get; set; } = "";
    }

    public class ExcelColumnMapping
    {
        public static readonly Dictionary<string, string[]> ColumnMappings = new Dictionary<string, string[]>
        {
            ["PozNo"] = new[] { "pozno", "poz_no", "poz", "poznum", "poznutr" },
            ["ImalatinCinsi"] = new[] { "imalatincinsi", "imalatin_cinsi", "imalat", "cinsi", "tanimi", "tanim", "aciklama" },
            ["Birim"] = new[] { "birim", "unit", "olcubirimi", "olcu_birimi" },
            ["Miktar"] = new[] { "miktar", "quantity", "adet", "sayi", "amount" },
            ["BirimFiyat"] = new[] { "birimfiyat", "birim_fiyat", "fiyat", "price", "unitprice", "cost" },
            ["Mahal"] = new[] { "mahal", "location", "yer", "konum", "bolum" },
            ["IscilikNakliyeMontaj"] = new[] { "isciliknakliyemontaj", "iscilik_nakliye_montaj", "iscilik", "labor", "işçilik", "montaj" },
            ["Malzeme"] = new[] { "malzeme", "material", "hammadde", "ham_madde" }
        };
    }

    public class BirimMapping
    {
        public static readonly Dictionary<string, EnumBirim> BirimMappings = new Dictionary<string, EnumBirim>(StringComparer.OrdinalIgnoreCase)
        {
            // Turkish mappings
            ["adet"] = EnumBirim.adet,
            ["ad"] = EnumBirim.adet,
            ["piece"] = EnumBirim.adet,

            ["metre"] = EnumBirim.metre,
            ["meter"] = EnumBirim.metre,
            ["m"] = EnumBirim.metre,

            ["metrekare"] = EnumBirim.m2,
            ["metrekarre"] = EnumBirim.m2,
            ["m2"] = EnumBirim.m2,
            ["m²"] = EnumBirim.m2,
            ["sqm"] = EnumBirim.m2,

            ["metreküp"] = EnumBirim.m3,
            ["metrekup"] = EnumBirim.m3,
            ["m3"] = EnumBirim.m3,
            ["m³"] = EnumBirim.m3,
            ["cbm"] = EnumBirim.m3,

            ["ton"] = EnumBirim.ton,
            ["t"] = EnumBirim.ton,

            ["kilogram"] = EnumBirim.kg,
            ["kilo"] = EnumBirim.kg,
            ["kg"] = EnumBirim.kg,

            ["litre"] = EnumBirim.lt,
            ["liter"] = EnumBirim.lt,
            ["lt"] = EnumBirim.lt,
            ["l"] = EnumBirim.lt,

            ["santimetre"] = EnumBirim.cm,
            ["santim"] = EnumBirim.cm,
            ["cm"] = EnumBirim.cm,

            ["milimetre"] = EnumBirim.mm,
            ["milim"] = EnumBirim.mm,
            ["mm"] = EnumBirim.mm,

            ["hizmet"] = EnumBirim.hizmet,
            ["service"] = EnumBirim.hizmet,
            ["servis"] = EnumBirim.hizmet,

            // Additional mappings
            ["varil"] = EnumBirim.varil,
            ["tüp"] = EnumBirim.tup,
            ["tup"] = EnumBirim.tup,
            ["koli"] = EnumBirim.koli,
            ["paket"] = EnumBirim.paket,
            ["torba"] = EnumBirim.torba,
            ["set"] = EnumBirim.set,
            ["kova"] = EnumBirim.kova,
            ["rulo"] = EnumBirim.rulo,
            ["takım"] = EnumBirim.takim,
            ["takim"] = EnumBirim.takim,
            ["kutu"] = EnumBirim.kutu
        };
    }
}