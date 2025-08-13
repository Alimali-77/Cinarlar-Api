// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Commands\ImportPozMetrajFromExcel\ImportPozMetrajFromExcelCommandResponse.cs (UPDATED)
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs; 

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.ImportPozMetrajFromExcel
{
    public class ImportPozMetrajFromExcelCommandResponse
    {
        public bool IsSuccess { get; set; }
        public int TotalRows { get; set; }
        public int SuccessCount { get; set; }
        public int ErrorCount { get; set; }
        public List<PozMetrajImportResult> Results { get; set; } = new(); 
        public List<string> GeneralErrors { get; set; } = new();
        public string ErrorMessage { get; set; } = "";
    }
}