using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Commands.CreateSozlesme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Commands.UpdateSozlesme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Queries.GetSozlesmeById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Queries.GetSozlesmeFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Sozlesmes.Queries.GetSozlesmeBilgileriRaporu;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SozlesmeController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ISozlesmeService _sozlesmeService;
        private readonly ILogger<SozlesmeController> _logger;

        public SozlesmeController(IMediator mediator, ISozlesmeService sozlesmeService, ILogger<SozlesmeController> logger)
        {
            _mediator = mediator;
            _sozlesmeService = sozlesmeService;
            _logger = logger;
        }

        [HttpPost("filter")]
        public async Task<IActionResult> GetFilter([FromBody] GetSozlesmeFilterQueryRequest request)
        {
            try
            {
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sozlesme filter");
                return BadRequest($"Sözleşme listesi alınamadı: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var request = new GetSozlesmeByIdQueryRequest { Id = id };
                var response = await _mediator.Send(request);

                if (response.Sozlesme == null)
                    return NotFound("Sözleşme bulunamadı.");

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sozlesme by id: {Id}", id);
                return BadRequest($"Sözleşme detayı alınamadı: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateSozlesmeCommandRequest request)
        {
            try
            {
                _logger.LogInformation("Creating sozlesme with data: {@Request}", request);

                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value.Errors.Count > 0)
                        .ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                        );

                    _logger.LogWarning("Model validation failed: {@Errors}", errors);
                    return BadRequest(new { message = "Validation failed", errors = errors });
                }

                var response = await _mediator.Send(request);

                if (response.IsSuccess)
                {
                    _logger.LogInformation("Sozlesme created successfully with id: {Id}", response.Id);
                    return Ok(new { message = "Sözleşme başarıyla oluşturuldu.", id = response.Id, isSuccess = true });
                }

                _logger.LogWarning("Sozlesme creation failed");
                return BadRequest(new { message = "Sözleşme oluşturulamadı. Lütfen tüm alanları kontrol edin.", isSuccess = false });
            }
            catch (ValidationException vex)
            {
                _logger.LogWarning(vex, "Validation error during sozlesme creation");
                return BadRequest(new { message = vex.Message, isSuccess = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating sozlesme");
                return BadRequest(new { message = $"Sözleşme oluşturulamadı: {ex.Message}", isSuccess = false });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateSozlesmeCommandRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState
                        .Where(x => x.Value.Errors.Count > 0)
                        .ToDictionary(
                            kvp => kvp.Key,
                            kvp => kvp.Value.Errors.Select(e => e.ErrorMessage).ToArray()
                        );

                    return BadRequest(new { message = "Validation failed", errors = errors });
                }

                var response = await _mediator.Send(request);

                if (response.IsSuccess)
                    return Ok(new { message = "Sözleşme başarıyla güncellendi.", isSuccess = true });

                return BadRequest(new { message = "Sözleşme güncellenemedi. Lütfen tüm alanları kontrol edin.", isSuccess = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating sozlesme");
                return BadRequest(new { message = $"Sözleşme güncellenemedi: {ex.Message}", isSuccess = false });
            }
        }

        [HttpGet("generate-html-report/{sozlesmeId}")]
        public async Task<IActionResult> GenerateHtmlReport(long sozlesmeId)
        {
            try
            {
                var htmlBytes = await _sozlesmeService.GenerateSozlesmeKapakAsync(sozlesmeId, CancellationToken.None);

                if (htmlBytes == null || htmlBytes.Length == 0)
                    return NotFound("Sözleşme bulunamadı.");

                var fileName = $"sozlesme_bilgileri_{sozlesmeId}_{DateTime.Now:yyyyMMdd_HHmmss}.html";
                return File(htmlBytes, "text/html", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating HTML report for sozlesme: {Id}", sozlesmeId);
                return BadRequest($"HTML raporu oluşturulamadı: {ex.Message}");
            }
        }

        [HttpGet("generate-pdf/{sozlesmeId}")]
        public async Task<IActionResult> GeneratePdf(long sozlesmeId)
        {
            try
            {
                var pdfBytes = await _sozlesmeService.GenerateCompactSozlesmePdfAsync(sozlesmeId, CancellationToken.None);

                if (pdfBytes == null || pdfBytes.Length == 0)
                    return NotFound("Sözleşme bulunamadı.");

                var fileName = $"sozlesme_raporu_{sozlesmeId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating PDF report for sozlesme: {Id}", sozlesmeId);
                return BadRequest($"PDF raporu oluşturulamadı: {ex.Message}");
            }
        }

        [HttpGet("preview-pdf/{sozlesmeId}")]
        public async Task<IActionResult> PreviewPdf(long sozlesmeId)
        {
            try
            {
                var pdfBytes = await _sozlesmeService.GenerateCompactSozlesmePdfAsync(sozlesmeId, CancellationToken.None);

                if (pdfBytes == null || pdfBytes.Length == 0)
                    return NotFound("Sözleşme bulunamadı.");

                return File(pdfBytes, "application/pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating PDF preview for sozlesme: {Id}", sozlesmeId);
                return BadRequest($"PDF önizlemesi oluşturulamadı: {ex.Message}");
            }
        }

        [HttpGet("bilgileri-raporu/{sozlesmeId}")]
        public async Task<IActionResult> GetBilgileriRaporu(long sozlesmeId)
        {
            try
            {
                var request = new GetSozlesmeBilgileriRaporuQueryRequest { SozlesmeId = sozlesmeId };
                var response = await _mediator.Send(request);

                if (response.Rapor == null)
                    return NotFound("Sözleşme bulunamadı.");

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sozlesme bilgileri raporu: {Id}", sozlesmeId);
                return BadRequest($"Sözleşme raporu alınamadı: {ex.Message}");
            }
        }

        [HttpGet("validate-contract-number")]
        public async Task<IActionResult> ValidateContractNumber([Required] string sozlesmeNumarasi, long? excludeId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sozlesmeNumarasi))
                    return BadRequest(new { message = "Sözleşme numarası boş olamaz.", isUnique = false });

                var isUnique = await _sozlesmeService.CheckSozlesmeNumarasiUniqueAsync(sozlesmeNumarasi, excludeId, CancellationToken.None);
                return Ok(new
                {
                    isUnique = isUnique,
                    message = isUnique ? "Sözleşme numarası kullanılabilir." : "Bu sözleşme numarası zaten kullanılıyor."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating contract number: {Number}", sozlesmeNumarasi);
                return BadRequest(new { message = $"Sözleşme numarası kontrol edilemedi: {ex.Message}", isUnique = false });
            }
        }

        [HttpPost("validate-dates")]
        public IActionResult ValidateDates([FromBody] ContractDateValidationRequest request)
        {
            try
            {
                var errors = new List<string>();

                if (request.SozlesmeImzaTarihi > request.SozlesmeBaslangicTarihi)
                    errors.Add("İmza tarihi başlangıç tarihinden büyük olamaz");

                if (request.YerTeslimTarihi.HasValue && request.YerTeslimTarihi > request.SozlesmeBaslangicTarihi)
                    errors.Add("Yer teslim tarihi başlangıç tarihinden büyük olamaz");

                if (request.SozlesmeBaslangicTarihi >= request.SozlesmeBitisTarihi)
                    errors.Add("Başlangıç tarihi bitiş tarihinden küçük olmalıdır");

                var calculatedDuration = (request.SozlesmeBitisTarihi - request.SozlesmeBaslangicTarihi).Days;
                if (request.IsinSuresiGun > 0 && Math.Abs(calculatedDuration - request.IsinSuresiGun) > 1)
                    errors.Add("İş süresi hesaplanan süre ile uyumlu değil");

                return Ok(new
                {
                    isValid = errors.Count == 0,
                    errors = errors,
                    calculatedDuration = calculatedDuration,
                    message = errors.Count == 0 ? "Tarihler geçerli." : "Lütfen tarihleri kontrol edin."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating dates");
                return BadRequest($"Tarih doğrulaması yapılamadı: {ex.Message}");
            }
        }

        [HttpPost("calculate-amounts")]
        public IActionResult CalculateAmounts([FromBody] FinancialCalculationRequest request)
        {
            try
            {
                if (request.SozlesmeBedeli <= 0)
                    return BadRequest("Sözleşme bedeli pozitif bir değer olmalıdır.");

                var calculations = new
                {
                    avansTutari = request.SozlesmeBedeli * request.AvansTutariYuzde / 100,
                    avansKesintisi = request.SozlesmeBedeli * request.AvansKesintisiYuzde / 100,
                    ihzaratMiktari = request.SozlesmeBedeli * request.IhzaratMiktariYuzde / 100,
                    nakitTeminatMiktari = request.SozlesmeBedeli * request.NakitTeminatYuzde / 100,
                    damgaVergisiTutari = request.SozlesmeBedeli * request.DamgaVergisiYuzde / 100,
                    kdvTevkifatiTutari = request.SozlesmeBedeli * request.KDVTevkifatiYuzde / 100,
                    stopajTutari = request.SozlesmeBedeli * request.StopajYuzde / 100,
                    toplamKesintiler = (request.SozlesmeBedeli * request.AvansKesintisiYuzde / 100) +
                        (request.SozlesmeBedeli * request.IhzaratMiktariYuzde / 100) +
                        (request.SozlesmeBedeli * request.DamgaVergisiYuzde / 100) +
                        (request.SozlesmeBedeli * request.StopajYuzde / 100) +
                        (request.SozlesmeBedeli * request.KDVTevkifatiYuzde / 100),
                    netOdenecekTutar = request.SozlesmeBedeli -
                        ((request.SozlesmeBedeli * request.AvansKesintisiYuzde / 100) +
                        (request.SozlesmeBedeli * request.IhzaratMiktariYuzde / 100) +
                        (request.SozlesmeBedeli * request.DamgaVergisiYuzde / 100) +
                        (request.SozlesmeBedeli * request.StopajYuzde / 100) +
                        (request.SozlesmeBedeli * request.KDVTevkifatiYuzde / 100))
                };

                return Ok(calculations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating amounts");
                return BadRequest($"Finansal hesaplama yapılamadı: {ex.Message}");
            }
        }

        [HttpGet("generate-complete-word/{sozlesmeId}")]
        public async Task<IActionResult> GenerateCompleteWord(long sozlesmeId)
        {
            try
            {
                var wordBytes = await _sozlesmeService.GenerateCompleteSozlesmeWordAsync(sozlesmeId, CancellationToken.None);

                if (wordBytes == null || wordBytes.Length == 0)
                    return NotFound("Sözleşme bulunamadı.");

                var fileName = $"tam_sozlesme_{sozlesmeId}_{DateTime.Now:yyyyMMdd_HHmmss}.docx";
                return File(wordBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating complete Word document for sozlesme: {Id}", sozlesmeId);
                return BadRequest($"Tam Word belgesi oluşturulamadı: {ex.Message}");
            }
        }

        [HttpPost("bulk-generate-complete-word")]
        public async Task<IActionResult> BulkGenerateCompleteSozlesmeWord([FromBody] BulkWordGenerationRequest request)
        {
            try
            {
                if (request.SozlesmeIds == null || !request.SozlesmeIds.Any())
                    return BadRequest("En az bir sözleşme seçilmelidir.");

                var bulkModel = new BulkContractOperationModel
                {
                    SozlesmeIds = request.SozlesmeIds,
                    Operation = "GenerateWord"
                };

                var result = await _sozlesmeService.BulkGenerateWordDocumentsAsync(bulkModel);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in bulk complete word generation");
                return BadRequest($"Toplu tam Word belgesi oluşturulamadı: {ex.Message}");
            }
        }

        [HttpPost("bulk-generate-pdf")]
        public async Task<IActionResult> BulkGeneratePdf([FromBody] BulkPdfGenerationRequest request)
        {
            try
            {
                if (request.SozlesmeIds == null || !request.SozlesmeIds.Any())
                    return BadRequest("En az bir sözleşme seçilmelidir.");

                var bulkModel = new BulkContractOperationModel
                {
                    SozlesmeIds = request.SozlesmeIds,
                    Operation = "GeneratePdf"
                };

                var result = await _sozlesmeService.BulkGeneratePdfDocumentsAsync(bulkModel);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in bulk PDF generation");
                return BadRequest($"Toplu PDF belgesi oluşturulamadı: {ex.Message}");
            }
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetContractSummary(long? projeId = null, long? sirketId = null)
        {
            try
            {
                var summary = await _sozlesmeService.GetContractSummaryAsync(projeId, sirketId);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting contract summary");
                return BadRequest($"Özet bilgiler alınamadı: {ex.Message}");
            }
        }

        [HttpGet("expiring")]
        public async Task<IActionResult> GetExpiringContracts(int daysFromNow = 30)
        {
            try
            {
                var expiringContracts = await _sozlesmeService.GetExpiringSozlesmesAsync(daysFromNow);
                return Ok(new { contracts = expiringContracts, totalCount = expiringContracts.Count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting expiring contracts");
                return BadRequest($"Süresi dolacak sözleşmeler alınamadı: {ex.Message}");
            }
        }
    }
}