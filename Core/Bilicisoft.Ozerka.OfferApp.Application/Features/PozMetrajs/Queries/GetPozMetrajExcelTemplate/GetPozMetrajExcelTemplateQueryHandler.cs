// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Queries\GetPozMetrajExcelTemplate\GetPozMetrajExcelTemplateQueryHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Queries.GetPozMetrajExcelTemplate
{
    public class GetPozMetrajExcelTemplateQueryHandler : IRequestHandler<GetPozMetrajExcelTemplateQueryRequest, GetPozMetrajExcelTemplateQueryResponse>
    {
        private readonly IExcelImportService _excelImportService;
        private readonly ILogger<GetPozMetrajExcelTemplateQueryHandler> _logger;

        public GetPozMetrajExcelTemplateQueryHandler(
            IExcelImportService excelImportService,
            ILogger<GetPozMetrajExcelTemplateQueryHandler> logger)
        {
            _excelImportService = excelImportService;
            _logger = logger;
        }

        public async Task<GetPozMetrajExcelTemplateQueryResponse> Handle(
            GetPozMetrajExcelTemplateQueryRequest request,
            CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Generating Excel template for PozMetraj import");

                var template = await _excelImportService.GeneratePozMetrajTemplateAsync();

                return new GetPozMetrajExcelTemplateQueryResponse
                {
                    FileContent = template.FileContent,
                    FileName = template.FileName,
                    ContentType = template.ContentType
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating Excel template");
                throw new InvalidOperationException($"Template oluşturulamadı: {ex.Message}");
            }
        }
    }
}