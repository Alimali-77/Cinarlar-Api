// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Commands\ImportPozMetrajFromExcel\ImportPozMetrajFromExcelCommandHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.ImportPozMetrajFromExcel
{
    public class ImportPozMetrajFromExcelCommandHandler : IRequestHandler<ImportPozMetrajFromExcelCommandRequest, ImportPozMetrajFromExcelCommandResponse>
    {
        private readonly IPozMetrajService _pozMetrajService;
        private readonly ILogger<ImportPozMetrajFromExcelCommandHandler> _logger;

        public ImportPozMetrajFromExcelCommandHandler(
            IPozMetrajService pozMetrajService,
            ILogger<ImportPozMetrajFromExcelCommandHandler> logger)
        {
            _pozMetrajService = pozMetrajService;
            _logger = logger;
        }

        public async Task<ImportPozMetrajFromExcelCommandResponse> Handle(
            ImportPozMetrajFromExcelCommandRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Processing Excel import request for Type: {Type}, YaklasikMaliyet: {YaklasikMaliyetId}, AltYukleniciSozlesme: {AltYukleniciSozlesmeId}, IsGrubu: {IsGrubuId}",
                    request.EnumPozMetrajTuru, request.YaklasikMaliyetId, request.AltYukleniciSozlesmeId, request.IsGrubuId);

                // Create the import request with the new structure
                var importRequest = new PozMetrajExcelImportRequest
                {
                    EnumPozMetrajTuru = request.EnumPozMetrajTuru,
                    YaklasikMaliyetId = request.YaklasikMaliyetId,
                    AltYukleniciSozlesmeId = request.AltYukleniciSozlesmeId,
                    IsGrubuId = request.IsGrubuId,
                    ExcelFile = request.ExcelFile
                };

                var result = await _pozMetrajService.ImportPozMetrajFromExcelAsync(importRequest, cancellationToken);

                return new ImportPozMetrajFromExcelCommandResponse
                {
                    IsSuccess = result.IsSuccess,
                    TotalRows = result.TotalRows,
                    SuccessCount = result.SuccessCount,
                    ErrorCount = result.ErrorCount,
                    Results = result.Results,
                    GeneralErrors = result.GeneralErrors,
                    ErrorMessage = result.ErrorMessage
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ImportPozMetrajFromExcelCommandHandler");
                return new ImportPozMetrajFromExcelCommandResponse
                {
                    IsSuccess = false,
                    ErrorMessage = $"Excel import işlemi başarısız: {ex.Message}"
                };
            }
        }
    }
}