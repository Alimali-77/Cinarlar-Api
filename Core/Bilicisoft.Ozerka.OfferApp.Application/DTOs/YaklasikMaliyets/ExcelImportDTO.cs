// src\Core\Bilicisoft.Ozerka.OfferApp.Application\DTOs\YaklasikMaliyets\ExcelImportDTO.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets
{
    public class PozMetrajExcelImportRequest
    {
        public long YaklasikMaliyetId { get; set; }
        public long IsGrubuId { get; set; }
        public IFormFile ExcelFile { get; set; }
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