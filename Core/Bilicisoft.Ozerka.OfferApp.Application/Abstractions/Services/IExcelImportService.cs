// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Abstractions\Services\IExcelImportService.cs (UPDATED)
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using Microsoft.AspNetCore.Http;

namespace Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services
{
    public interface IExcelImportService
    {
        Task<PozMetrajExcelImportResponse> ImportPozMetrajFromExcelAsync(
            long yaklasikMaliyetId,
            long isGrubuId,
            IFormFile excelFile,
            CancellationToken cancellationToken);

        Task<List<PozMetrajExcelRowData>> ParseExcelFileAsync(IFormFile excelFile);
        bool ValidateExcelFile(IFormFile excelFile, out List<string> errors);
        Task<ExcelTemplateResponse> GeneratePozMetrajTemplateAsync();
    }
}