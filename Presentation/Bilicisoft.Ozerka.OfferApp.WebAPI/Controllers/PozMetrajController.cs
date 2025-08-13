// src\Presentation\Bilicisoft.Ozerka.OfferApp.WebAPI\Controllers\PozMetrajController.cs
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.CreatePozMetraj;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.UpdatePozMetraj;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.DeletePozMetraj;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.SendToSatinalma;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.ImportPozMetrajFromExcel;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Queries.GetPozMetrajsByYaklasikMaliyetId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Queries.GetPozMetrajExcelTemplate;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PozMetrajController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IPozMetrajService _pozMetrajService;
        private readonly ILogger<PozMetrajController> _logger;

        public PozMetrajController(IMediator mediator, IPozMetrajService pozMetrajService, ILogger<PozMetrajController> logger)
        {
            _mediator = mediator;
            _pozMetrajService = pozMetrajService;
            _logger = logger;
        }

        // UPDATED: Support both parent types
        [HttpPost("byParent")]
        public async Task<IActionResult> GetByParent([FromBody] GetPozMetrajsByParentRequest request)
        {
            try
            {
                _logger.LogInformation("Getting PozMetraj by Parent - Type: {Type}, YaklasikMaliyetId: {YaklasikMaliyetId}, AltYukleniciSozlesmeId: {AltYukleniciSozlesmeId}",
                    request.EnumPozMetrajTuru, request.YaklasikMaliyetId, request.AltYukleniciSozlesmeId);

                var filterModel = new PozMetrajFilterModel
                {
                    EnumPozMetrajTuru = request.EnumPozMetrajTuru,
                    YaklasikMaliyetId = request.YaklasikMaliyetId,
                    AltYukleniciSozlesmeId = request.AltYukleniciSozlesmeId,
                    IsGrubuId = request.IsGrubuId,
                    IncludeChildGroups = request.IncludeChildGroups,
                    Mahal = request.Mahal,
                    IsSatinalmaGonderildi = request.IsSatinalmaGonderildi
                };

                var pozMetrajlar = await _pozMetrajService.GetPozMetrajsAsync(filterModel, default);
                var mappedData = pozMetrajlar.Select(p => MapPozMetrajToVM(p)).ToList();

                return Ok(new { pozMetrajlar = mappedData });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PozMetraj by Parent");
                return Ok(new { pozMetrajlar = new List<PozMetrajVM>() });
            }
        }

        // BACKWARD COMPATIBILITY: Keep the old endpoint
        [HttpPost("byYaklasikMaliyet")]
        public async Task<IActionResult> GetByYaklasikMaliyetId([FromBody] GetPozMetrajsByYaklasikMaliyetIdQueryRequest request)
        {
            try
            {
                if (request.YaklasikMaliyetId <= 0)
                {
                    return BadRequest(new { error = "Invalid YaklasikMaliyetId" });
                }

                var response = await _mediator.Send(request);
                return Ok(new { pozMetrajlar = response.pozMetrajlar });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PozMetraj by YaklasikMaliyet ID");
                return Ok(new { pozMetrajlar = new List<PozMetrajVM>() });
            }
        }

        // NEW: Get PozMetraj by AltYukleniciSozlesme
        [HttpGet("by-altyuklenicisozlesme/{altYukleniciSozlesmeId}")]
        public async Task<IActionResult> GetByAltYukleniciSozlesme(long altYukleniciSozlesmeId)
        {
            try
            {
                var pozMetrajlar = await _pozMetrajService.GetPozMetrajsByAltYukleniciSozlesmeAsync(altYukleniciSozlesmeId, default);
                var mappedData = pozMetrajlar.Select(p => MapPozMetrajToVM(p)).ToList();
                return Ok(new { pozMetrajlar = mappedData, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PozMetraj by AltYukleniciSozlesme");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        // UPDATED: Support both parent types
        [HttpGet("by-isgrubu")]
        public async Task<IActionResult> GetByIsGrubu([FromQuery] long? yaklasikMaliyetId, [FromQuery] long? altYukleniciSozlesmeId, [FromQuery] long isGrubuId, [FromQuery] bool includeChildren = false)
        {
            try
            {
                var pozMetrajlar = await _pozMetrajService.GetPozMetrajsByIsGrubuAsync(yaklasikMaliyetId, altYukleniciSozlesmeId, isGrubuId, includeChildren, default);
                var mappedData = pozMetrajlar.Select(p => MapPozMetrajToVM(p)).ToList();
                return Ok(new { pozMetrajlar = mappedData, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting PozMetraj by IsGrubu");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePozMetrajCommandRequest request)
        {
            try
            {
                request.PozNo = request.PozNo ?? "";
                request.ImalatinCinsi = request.ImalatinCinsi ?? "";
                request.Mahal = request.Mahal ?? "";

                // NEW: Validate PozMetrajTuru and parent configuration
                if (request.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet)
                {
                    if (!request.YaklasikMaliyetId.HasValue || request.YaklasikMaliyetId.Value <= 0)
                    {
                        return Ok(new CreatePozMetrajCommandResponse
                        {
                            IsSuccess = false,
                            Id = 0
                        });
                    }
                    if (request.AltYukleniciSozlesmeId.HasValue)
                    {
                        request.AltYukleniciSozlesmeId = null; // Clear conflicting ID
                    }
                }
                else if (request.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme)
                {
                    if (!request.AltYukleniciSozlesmeId.HasValue || request.AltYukleniciSozlesmeId.Value <= 0)
                    {
                        return Ok(new CreatePozMetrajCommandResponse
                        {
                            IsSuccess = false,
                            Id = 0
                        });
                    }
                    if (request.YaklasikMaliyetId.HasValue)
                    {
                        request.YaklasikMaliyetId = null; // Clear conflicting ID
                    }
                }

                if (!Enum.IsDefined(typeof(EnumBirim), request.EnumBirim))
                {
                    return Ok(new CreatePozMetrajCommandResponse
                    {
                        IsSuccess = false,
                        Id = 0
                    });
                }

                _logger.LogInformation("Creating PozMetraj with Type: {Type}, IscilikNakliyeMontaj: {IscilikNakliyeMontaj}, Malzeme: {Malzeme}",
                    request.EnumPozMetrajTuru, request.IscilikNakliyeMontaj, request.Malzeme);

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating PozMetraj");
                return Ok(new CreatePozMetrajCommandResponse
                {
                    IsSuccess = false,
                    Id = 0
                });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdatePozMetrajCommandRequest request)
        {
            try
            {
                request.PozNo = request.PozNo ?? "";
                request.ImalatinCinsi = request.ImalatinCinsi ?? "";
                request.Mahal = request.Mahal ?? "";

                // NEW: Validate PozMetrajTuru and parent configuration
                if (request.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet)
                {
                    if (!request.YaklasikMaliyetId.HasValue || request.YaklasikMaliyetId.Value <= 0)
                    {
                        return Ok(new UpdatePozMetrajCommandResponse
                        {
                            IsSuccess = false,
                            ErrorMessage = "YaklasikMaliyet türü için YaklasikMaliyetId gereklidir"
                        });
                    }
                    if (request.AltYukleniciSozlesmeId.HasValue)
                    {
                        request.AltYukleniciSozlesmeId = null; // Clear conflicting ID
                    }
                }
                else if (request.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme)
                {
                    if (!request.AltYukleniciSozlesmeId.HasValue || request.AltYukleniciSozlesmeId.Value <= 0)
                    {
                        return Ok(new UpdatePozMetrajCommandResponse
                        {
                            IsSuccess = false,
                            ErrorMessage = "AltYukleniciSozlesme türü için AltYukleniciSozlesmeId gereklidir"
                        });
                    }
                    if (request.YaklasikMaliyetId.HasValue)
                    {
                        request.YaklasikMaliyetId = null; // Clear conflicting ID
                    }
                }

                if (!Enum.IsDefined(typeof(EnumBirim), request.EnumBirim))
                {
                    return Ok(new UpdatePozMetrajCommandResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = $"Invalid EnumBirim value: {request.EnumBirim}"
                    });
                }

                if (!request.SecilenFiyat.HasValue || request.SecilenFiyat.Value <= 0)
                {
                    request.SecilenFiyat = request.BirimFiyat > 0 ? request.BirimFiyat : 1;
                }

                _logger.LogInformation("Updating PozMetraj ID: {Id} with Type: {Type}, IscilikNakliyeMontaj: {IscilikNakliyeMontaj}, Malzeme: {Malzeme}",
                    request.Id, request.EnumPozMetrajTuru, request.IscilikNakliyeMontaj, request.Malzeme);

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating PozMetraj");
                return Ok(new UpdatePozMetrajCommandResponse
                {
                    IsSuccess = false,
                    ErrorMessage = $"Controller error: {ex.Message}"
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var request = new DeletePozMetrajCommandRequest { Id = id };
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting PozMetraj");
                return Ok(new DeletePozMetrajCommandResponse { IsSuccess = false });
            }
        }

        [HttpPost("send-to-satinalma")]
        public async Task<IActionResult> SendToSatinalma([FromBody] SendToSatinalmaCommandRequest request)
        {
            try
            {
                if (request.PozMetrajIds == null || request.PozMetrajIds.Count == 0 || request.PozMetrajIds.TrueForAll(id => id <= 0))
                {
                    return Ok(new SendToSatinalmaCommandResponse
                    {
                        IsSuccess = false,
                        PozMetrajSatinalmas = new List<PozMetrajSatinalmaVM>()
                    });
                }

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending to Satinalma");
                return Ok(new SendToSatinalmaCommandResponse
                {
                    IsSuccess = false,
                    PozMetrajSatinalmas = new List<PozMetrajSatinalmaVM>()
                });
            }
        }

        // UPDATED: Support both parent types for Excel import
        [HttpPost("import-from-excel")]
        public async Task<IActionResult> ImportFromExcel([FromForm] ImportFromExcelRequest request)
        {
            try
            {

                _logger.LogInformation("Starting Excel import for Type: {Type}, YaklasikMaliyet: {YaklasikMaliyetId}, AltYukleniciSozlesme: {AltYukleniciSozlesmeId}, IsGrubu: {IsGrubuId}",
                    request.EnumPozMetrajTuru, request.YaklasikMaliyetId, request.AltYukleniciSozlesmeId, request.IsGrubuId);

                if (request.IsGrubuId <= 0)
                {
                    return BadRequest(new ImportPozMetrajFromExcelCommandResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "Geçersiz IsGrubuId"
                    });
                }

                // NEW: Validate parent configuration based on type
                if (request.EnumPozMetrajTuru == EnumPozMetrajTuru.YaklasikMaliyet)
                {
                    if (!request.YaklasikMaliyetId.HasValue || request.YaklasikMaliyetId.Value <= 0)
                    {
                        return BadRequest(new ImportPozMetrajFromExcelCommandResponse
                        {
                            IsSuccess = false,
                            ErrorMessage = "YaklasikMaliyet türü için YaklasikMaliyetId gereklidir"
                        });
                    }
                }
                else if (request.EnumPozMetrajTuru == EnumPozMetrajTuru.AltYukleniciSozlesme)
                {
                    if (!request.AltYukleniciSozlesmeId.HasValue || request.AltYukleniciSozlesmeId.Value <= 0)
                    {
                        return BadRequest(new ImportPozMetrajFromExcelCommandResponse
                        {
                            IsSuccess = false,
                            ErrorMessage = "AltYukleniciSozlesme türü için AltYukleniciSozlesmeId gereklidir"
                        });
                    }
                }

                if (request.ExcelFile == null || request.ExcelFile.Length == 0)
                {
                    return BadRequest(new ImportPozMetrajFromExcelCommandResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "Excel dosyası seçilmedi"
                    });
                }

                var command = new ImportPozMetrajFromExcelCommandRequest
                {
                    EnumPozMetrajTuru = request.EnumPozMetrajTuru,
                    YaklasikMaliyetId = request.YaklasikMaliyetId,
                    AltYukleniciSozlesmeId = request.AltYukleniciSozlesmeId,
                    IsGrubuId = request.IsGrubuId,
                    ExcelFile = request.ExcelFile
                };

                var importRequest = new PozMetrajExcelImportRequest
                {
                    EnumPozMetrajTuru = request.EnumPozMetrajTuru,
                    YaklasikMaliyetId = request.YaklasikMaliyetId,
                    AltYukleniciSozlesmeId = request.AltYukleniciSozlesmeId,
                    IsGrubuId = request.IsGrubuId,
                    ExcelFile = request.ExcelFile
                };

                var response = await _pozMetrajService.ImportPozMetrajFromExcelAsync(importRequest, default);

                _logger.LogInformation("Excel import completed. Success: {SuccessCount}, Errors: {ErrorCount}",
                    response.SuccessCount, response.ErrorCount);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during Excel import");
                return Ok(new ImportPozMetrajFromExcelCommandResponse
                {
                    IsSuccess = false,
                    ErrorMessage = $"Excel import hatası: {ex.Message}"
                });
            }
        }

        [HttpGet("excel-template")]
        public async Task<IActionResult> DownloadExcelTemplate()
        {
            try
            {
                _logger.LogInformation("Generating Excel template for download");

                var request = new GetPozMetrajExcelTemplateQueryRequest();
                var response = await _mediator.Send(request);

                return File(response.FileContent, response.ContentType, response.FileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error generating Excel template");
                return BadRequest(new { error = "Template oluşturulamadı", details = ex.Message });
            }
        }

        [HttpPost("bulk-update-isgrubu")]
        public async Task<IActionResult> BulkUpdateIsGrubu([FromBody] BulkUpdatePozMetrajIsGrubuRequest request)
        {
            try
            {
                if (request.PozMetrajIds == null || !request.PozMetrajIds.Any())
                {
                    return BadRequest(new { message = "Seçilen poz metraj bulunamadı.", isSuccess = false });
                }

                var isSuccess = await _pozMetrajService.BulkUpdatePozMetrajIsGrubuAsync(request.PozMetrajIds, request.IsGrubuId, default);

                if (!isSuccess)
                {
                    return BadRequest(new { message = "Toplu iş grubu güncellemesi başarısız.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "Poz metrajların iş grubu başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk updating IsGrubu for PozMetraj");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        // UPDATED: Support both parent types for cost summary
        [HttpGet("isgrubu-cost-summary")]
        public async Task<IActionResult> GetIsGrubuCostSummary([FromQuery] long? yaklasikMaliyetId, [FromQuery] long? altYukleniciSozlesmeId)
        {
            try
            {
                var summary = await _pozMetrajService.GetIsGrubuMaliyetOzetAsync(yaklasikMaliyetId, altYukleniciSozlesmeId, default);
                return Ok(new { summary, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting IsGrubu cost summary");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        // UPDATED: Support both parent types for percentage
        [HttpGet("isgrubu-percentage")]
        public async Task<IActionResult> GetIsGrubuPercentage([FromQuery] long? yaklasikMaliyetId, [FromQuery] long? altYukleniciSozlesmeId)
        {
            try
            {
                var percentages = await _pozMetrajService.GetIsGrubuPursantajAsync(yaklasikMaliyetId, altYukleniciSozlesmeId, default);
                return Ok(new { percentages, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting IsGrubu percentages");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        // UPDATED: Support both parent types for Teknik Ofis summary
        [HttpGet("teknik-ofis-summary")]
        public async Task<IActionResult> GetTeknikOfisCostSummary([FromQuery] long? yaklasikMaliyetId, [FromQuery] long? altYukleniciSozlesmeId)
        {
            try
            {
                var summary = await _pozMetrajService.GetTeknikOfisCostSummaryAsync(yaklasikMaliyetId, altYukleniciSozlesmeId, default);
                return Ok(new { summary, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting Teknik Ofis cost summary");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("copy-yaklasik-to-ham")]
        public async Task<IActionResult> CopyYaklasikMaliyetToHamMaliyet([FromBody] CopyYaklasikMaliyetToHamMaliyetRequest request)
        {
            try
            {
                _logger.LogInformation("Starting copy YaklasikMaliyet to HamMaliyet for {Count} PozMetraj items",
                    request.PozMetrajIds?.Count ?? 0);

                if (request.PozMetrajIds == null || !request.PozMetrajIds.Any())
                {
                    return BadRequest(new CopyYaklasikMaliyetToHamMaliyetResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "No PozMetraj IDs provided"
                    });
                }

                var response = await _pozMetrajService.CopyYaklasikMaliyetToHamMaliyetAsync(request.PozMetrajIds, default);

                if (response.IsSuccess)
                {
                    _logger.LogInformation("Successfully copied YaklasikMaliyet to HamMaliyet for {UpdatedCount} items",
                        response.UpdatedCount);
                }
                else
                {
                    _logger.LogWarning("Failed to copy YaklasikMaliyet to HamMaliyet: {ErrorMessage}",
                        response.ErrorMessage);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error copying YaklasikMaliyet to HamMaliyet");
                return Ok(new CopyYaklasikMaliyetToHamMaliyetResponse
                {
                    IsSuccess = false,
                    ErrorMessage = $"Error during copy operation: {ex.Message}"
                });
            }
        }

        // UPDATED: Helper method to map PozMetraj entity to ViewModel
        private PozMetrajVM MapPozMetrajToVM(PozMetraj entity)
        {
            return new PozMetrajVM
            {
                Id = entity.Id,
                EnumPozMetrajTuru = entity.EnumPozMetrajTuru,
                EnumPozMetrajTuruAd = GetPozMetrajTuruDisplayName(entity.EnumPozMetrajTuru),
                YaklasikMaliyetId = entity.YaklasikMaliyetId,
                AltYukleniciSozlesmeId = entity.AltYukleniciSozlesmeId,
                AltYukleniciSozlesmeNumarasi = entity.AltYukleniciSozlesme?.SozlesmeNumarasi ?? "",
                TedarikciAd = entity.AltYukleniciSozlesme?.Tedarikci?.Ad ?? "",
                PozId = entity.PozId,
                IsGrubuId = entity.IsGrubuId,
                IsGrubuAd = entity.IsGrubu?.Ad ?? "",
                IsGrubuFullPath = entity.IsGrubu?.FullPath ?? "",
                PozNo = entity.PozNo ?? "",
                ImalatinCinsi = entity.ImalatinCinsi ?? "",
                EnumBirim = entity.EnumBirim,
                EnumBirimAd = entity.EnumBirim.ToString(),
                Miktar = entity.Miktar,
                BirimFiyat = entity.BirimFiyat,
                IsElleGiris = entity.IsElleGiris,
                SatinalmaIscilik = entity.SatinalmaIscilik,
                SatinalmaNakliye = entity.SatinalmaNakliye,
                SatinalmaMontaj = entity.SatinalmaMontaj,
                SatinalmaToplamFiyat = entity.SatinalmaToplamFiyat,
                IscilikNakliyeMontaj = entity.IscilikNakliyeMontaj,
                Malzeme = entity.Malzeme,
                SecilenFiyat = entity.SecilenFiyat,
                ToplamYaklasikMaliyet = entity.ToplamYaklasikMaliyet,
                ToplamHamMaliyet = entity.ToplamHamMaliyet,
                MuteahhitKari = entity.MuteahhitKari,
                ToplamHamMaliyetWithKar = entity.ToplamHamMaliyetWithKar,
                // NO ToplamTutar - removed!
                Mahal = entity.Mahal ?? "",
                TalepId = entity.TalepId,
                IsSatinalmaGonderildi = entity.IsSatinalmaGonderildi
            };
        }

        private string GetPozMetrajTuruDisplayName(EnumPozMetrajTuru turu)
        {
            return turu switch
            {
                EnumPozMetrajTuru.YaklasikMaliyet => "Yaklaşık Maliyet",
                EnumPozMetrajTuru.AltYukleniciSozlesme => "Alt Yüklenici Sözleşmesi",
                _ => turu.ToString()
            };
        }
    }

    // UPDATED: Request classes to support both parent types
    public class GetPozMetrajsByParentRequest
    {
        public EnumPozMetrajTuru? EnumPozMetrajTuru { get; set; }
        public long? YaklasikMaliyetId { get; set; }
        public long? AltYukleniciSozlesmeId { get; set; }
        public long? IsGrubuId { get; set; }
        public bool IncludeChildGroups { get; set; } = false;
        public string Mahal { get; set; } = "";
        public bool? IsSatinalmaGonderildi { get; set; }
    }

    public class ImportFromExcelRequest
    {
        public EnumPozMetrajTuru EnumPozMetrajTuru { get; set; } = EnumPozMetrajTuru.YaklasikMaliyet;
        public long? YaklasikMaliyetId { get; set; }
        public long? AltYukleniciSozlesmeId { get; set; }
        public long IsGrubuId { get; set; }
        public IFormFile ExcelFile { get; set; }
    }

    public class BulkUpdatePozMetrajIsGrubuRequest
    {
        public List<long> PozMetrajIds { get; set; } = new List<long>();
        public long? IsGrubuId { get; set; }
    }
}