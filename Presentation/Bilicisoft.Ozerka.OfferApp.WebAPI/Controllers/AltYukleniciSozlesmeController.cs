using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Commands.CreateAltYukleniciSozlesme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Commands.UpdateAltYukleniciSozlesme;
using Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Queries.GetAltYukleniciSozlesmeById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Queries.GetAltYukleniciSozlesmeFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciSozlesmes.Queries.GetAltYukleniciSozlesmeBilgileriRaporu;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AltYukleniciSozlesmeController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IAltYukleniciSozlesmeService _altYukleniciSozlesmeService;
        private readonly ILogger<AltYukleniciSozlesmeController> _logger;

        public AltYukleniciSozlesmeController(IMediator mediator, IAltYukleniciSozlesmeService altYukleniciSozlesmeService, ILogger<AltYukleniciSozlesmeController> logger)
        {
            _mediator = mediator;
            _altYukleniciSozlesmeService = altYukleniciSozlesmeService;
            _logger = logger;
        }

        [HttpPost("filter")]
        public async Task<IActionResult> GetFilter([FromBody] GetAltYukleniciSozlesmeFilterQueryRequest request)
        {
            try
            {
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting alt yüklenici sözleşme filter");
                return BadRequest($"Alt yüklenici sözleşme listesi alınamadı: {ex.Message}");
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var request = new GetAltYukleniciSozlesmeByIdQueryRequest { Id = id };
                var response = await _mediator.Send(request);

                if (response.AltYukleniciSozlesme == null)
                    return NotFound("Alt yüklenici sözleşmesi bulunamadı.");

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting alt yüklenici sözleşme by id: {Id}", id);
                return BadRequest($"Alt yüklenici sözleşme detayı alınamadı: {ex.Message}");
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateAltYukleniciSozlesmeCommandRequest request)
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
                    return Ok(new { message = "Alt yüklenici sözleşmesi başarıyla oluşturuldu.", id = response.Id, isSuccess = true });

                return BadRequest(new { message = "Alt yüklenici sözleşmesi oluşturulamadı.", isSuccess = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating alt yüklenici sözleşme");
                return BadRequest(new { message = $"Alt yüklenici sözleşmesi oluşturulamadı: {ex.Message}", isSuccess = false });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateAltYukleniciSozlesmeCommandRequest request)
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
                    return Ok(new { message = "Alt yüklenici sözleşmesi başarıyla güncellendi.", isSuccess = true });

                return BadRequest(new { message = "Alt yüklenici sözleşmesi güncellenemedi.", isSuccess = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating alt yüklenici sözleşme");
                return BadRequest(new { message = $"Alt yüklenici sözleşmesi güncellenemedi: {ex.Message}", isSuccess = false });
            }
        }

        [HttpGet("generate-html-report/{altYukleniciSozlesmeId}")]
        public async Task<IActionResult> GenerateHtmlReport(long altYukleniciSozlesmeId)
        {
            try
            {
                var htmlBytes = await _altYukleniciSozlesmeService.GenerateAltYukleniciSozlesmeKapakAsync(altYukleniciSozlesmeId, CancellationToken.None);

                if (htmlBytes == null || htmlBytes.Length == 0)
                    return NotFound("Alt yüklenici sözleşmesi bulunamadı.");

                var fileName = $"alt_yuklenici_sozlesme_bilgileri_{altYukleniciSozlesmeId}_{DateTime.Now:yyyyMMdd_HHmmss}.html";
                return File(htmlBytes, "text/html", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating HTML report for alt yüklenici sözleşme: {Id}", altYukleniciSozlesmeId);
                return BadRequest($"HTML raporu oluşturulamadı: {ex.Message}");
            }
        }

        [HttpGet("generate-pdf/{altYukleniciSozlesmeId}")]
        public async Task<IActionResult> GeneratePdf(long altYukleniciSozlesmeId)
        {
            try
            {
                var pdfBytes = await _altYukleniciSozlesmeService.GenerateCompactAltYukleniciSozlesmePdfAsync(altYukleniciSozlesmeId, CancellationToken.None);

                if (pdfBytes == null || pdfBytes.Length == 0)
                    return NotFound("Alt yüklenici sözleşmesi bulunamadı.");

                var fileName = $"alt_yuklenici_sozlesme_raporu_{altYukleniciSozlesmeId}_{DateTime.Now:yyyyMMdd_HHmmss}.pdf";
                return File(pdfBytes, "application/pdf", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating PDF report for alt yüklenici sözleşme: {Id}", altYukleniciSozlesmeId);
                return BadRequest($"PDF raporu oluşturulamadı: {ex.Message}");
            }
        }

        [HttpGet("preview-pdf/{altYukleniciSozlesmeId}")]
        public async Task<IActionResult> PreviewPdf(long altYukleniciSozlesmeId)
        {
            try
            {
                var pdfBytes = await _altYukleniciSozlesmeService.GenerateCompactAltYukleniciSozlesmePdfAsync(altYukleniciSozlesmeId, CancellationToken.None);

                if (pdfBytes == null || pdfBytes.Length == 0)
                    return NotFound("Alt yüklenici sözleşmesi bulunamadı.");

                return File(pdfBytes, "application/pdf");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating PDF preview for alt yüklenici sözleşme: {Id}", altYukleniciSozlesmeId);
                return BadRequest($"PDF önizlemesi oluşturulamadı: {ex.Message}");
            }
        }

        [HttpGet("bilgileri-raporu/{altYukleniciSozlesmeId}")]
        public async Task<IActionResult> GetBilgileriRaporu(long altYukleniciSozlesmeId)
        {
            try
            {
                var request = new GetAltYukleniciSozlesmeBilgileriRaporuQueryRequest { AltYukleniciSozlesmeId = altYukleniciSozlesmeId };
                var response = await _mediator.Send(request);

                if (response.Rapor == null)
                    return NotFound("Alt yüklenici sözleşmesi bulunamadı.");

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting alt yüklenici sözleşme bilgileri raporu: {Id}", altYukleniciSozlesmeId);
                return BadRequest($"Alt yüklenici sözleşme raporu alınamadı: {ex.Message}");
            }
        }

        [HttpGet("generate-complete-word/{altYukleniciSozlesmeId}")]
        public async Task<IActionResult> GenerateCompleteWord(long altYukleniciSozlesmeId)
        {
            try
            {
                _logger.LogInformation("Generating Word document for AltYuklenici ID: {Id}", altYukleniciSozlesmeId);

                var wordBytes = await _altYukleniciSozlesmeService.GenerateCompleteAltYukleniciSozlesmeWordAsync(altYukleniciSozlesmeId, CancellationToken.None);

                if (wordBytes == null || wordBytes.Length == 0)
                {
                    _logger.LogWarning("Word document generation returned null or empty for ID: {Id}", altYukleniciSozlesmeId);
                    return NotFound("Alt yüklenici sözleşmesi bulunamadı.");
                }

                var fileName = $"tam_alt_yuklenici_sozlesme_{altYukleniciSozlesmeId}_{DateTime.Now:yyyyMMdd_HHmmss}.docx";
                _logger.LogInformation("Successfully generated Word document for ID: {Id}, Size: {Size} bytes", altYukleniciSozlesmeId, wordBytes.Length);

                return File(wordBytes, "application/vnd.openxmlformats-officedocument.wordprocessingml.document", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating complete Word document for alt yüklenici sözleşme: {Id}", altYukleniciSozlesmeId);
                return BadRequest($"Tam Word belgesi oluşturulamadı: {ex.Message}");
            }
        }

        [HttpGet("validate-contract-number")]
        public async Task<IActionResult> ValidateContractNumber([Required] string sozlesmeNumarasi, long? excludeId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(sozlesmeNumarasi))
                    return BadRequest(new { message = "Sözleşme numarası boş olamaz.", isUnique = false });

                var isUnique = await _altYukleniciSozlesmeService.CheckAltYukleniciSozlesmeNumarasiUniqueAsync(sozlesmeNumarasi, excludeId, CancellationToken.None);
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
        public IActionResult ValidateDates([FromBody] AltYukleniciDateValidationRequest request)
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
        public IActionResult CalculateAmounts([FromBody] AltYukleniciAmountCalculationRequest request)
        {
            try
            {
                if (request.SozlesmeBedeli <= 0)
                    return BadRequest("Sözleşme bedeli pozitif bir değer olmalıdır.");

                var calculations = new
                {
                    avansTutari = request.SozlesmeBedeli * request.AvansTutariYuzde / 100,
                    avansKesintisi = request.SozlesmeBedeli * request.AvansKesintisiYuzde / 100,
                    netOdenecekTutar = request.SozlesmeBedeli - (request.SozlesmeBedeli * request.AvansKesintisiYuzde / 100),
                    kesinTeminatOrani = request.SozlesmeBedeli > 0 ? (request.KesinTeminatTutari / request.SozlesmeBedeli) * 100 : 0
                };

                return Ok(calculations);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating amounts");
                return BadRequest($"Finansal hesaplama yapılamadı: {ex.Message}");
            }
        }

        [HttpPost("bulk-generate-complete-word")]
        public async Task<IActionResult> BulkGenerateCompleteWord([FromBody] AltYukleniciBulkWordGenerationRequest request)
        {
            try
            {
                if (request.AltYukleniciSozlesmeIds == null || !request.AltYukleniciSozlesmeIds.Any())
                    return BadRequest("En az bir alt yüklenici sözleşmesi seçilmelidir.");

                var bulkModel = new BulkContractOperationModel
                {
                    SozlesmeIds = request.AltYukleniciSozlesmeIds
                };

                var result = await _altYukleniciSozlesmeService.BulkGenerateAltYukleniciWordDocumentsAsync(bulkModel);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in bulk complete word generation");
                return BadRequest($"Toplu tam Word belgesi oluşturulamadı: {ex.Message}");
            }
        }

        [HttpPost("bulk-generate-pdf")]
        public async Task<IActionResult> BulkGeneratePdf([FromBody] AltYukleniciBulkPdfGenerationRequest request)
        {
            try
            {
                if (request.AltYukleniciSozlesmeIds == null || !request.AltYukleniciSozlesmeIds.Any())
                    return BadRequest("En az bir alt yüklenici sözleşmesi seçilmelidir.");

                var bulkModel = new BulkContractOperationModel
                {
                    SozlesmeIds = request.AltYukleniciSozlesmeIds
                };

                var result = await _altYukleniciSozlesmeService.BulkGenerateAltYukleniciPdfDocumentsAsync(bulkModel);

                return Ok(result);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in bulk PDF generation");
                return BadRequest($"Toplu PDF belgesi oluşturulamadı: {ex.Message}");
            }
        }

        [HttpGet("summary")]
        public async Task<IActionResult> GetContractSummary(long? sozlesmeId = null, long? tedarikciId = null)
        {
            try
            {
                var summary = await _altYukleniciSozlesmeService.GetAltYukleniciContractSummaryAsync(sozlesmeId, tedarikciId);
                return Ok(summary);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting alt yüklenici contract summary");
                return BadRequest($"Özet bilgiler alınamadı: {ex.Message}");
            }
        }

        [HttpGet("expiring")]
        public async Task<IActionResult> GetExpiringContracts(int daysFromNow = 30)
        {
            try
            {
                var expiringContracts = await _altYukleniciSozlesmeService.GetExpiringAltYukleniciSozlesmesAsync(daysFromNow);
                return Ok(new { contracts = expiringContracts, totalCount = expiringContracts.Count });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting expiring alt yüklenici contracts");
                return BadRequest($"Süresi dolacak sözleşmeler alınamadı: {ex.Message}");
            }
        }
    }
}