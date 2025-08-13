using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.CreateProje;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.UpdateProje;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.SendToApproval;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.ApproveProje;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Queries.GetProjeById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Queries.GetProjeFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Queries.GetProjeApprovalPending;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjeController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ProjeController> _logger;

        public ProjeController(IMediator mediator, ILogger<ProjeController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpPost("filter")]
        public async Task<IActionResult> GetFilter([FromBody] GetProjeFilterQueryRequest request)
        {
            try
            {
                // Default values if not provided
                if (request.Page <= 0) request.Page = 1;
                if (request.Size <= 0) request.Size = 10;

                _logger.LogInformation("Getting filtered projects with page {Page}, size {Size}", request.Page, request.Size);
                var response = await _mediator.Send(request);

                _logger.LogInformation("Successfully retrieved {Count} projects out of {Total} total",
                    response.Datas?.Count ?? 0, response.TotalCount);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting filtered projects");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                _logger.LogInformation("Getting project with ID {Id}", id);
                var request = new GetProjeByIdQueryRequest { Id = id };
                var response = await _mediator.Send(request);

                if (response?.Proje == null)
                {
                    _logger.LogWarning("Project with ID {Id} not found", id);
                    return NotFound(new
                    {
                        message = $"Proje ID {id} bulunamadı",
                        statusCode = 404,
                        isSuccess = false
                    });
                }

                _logger.LogInformation("Successfully retrieved project with ID {Id}, Name: {Name}",
                    id, response.Proje.ProjeAdi);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting project with ID {Id}", id);
                return StatusCode(500, new
                {
                    errorMessage = ex.Message,
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }

        [HttpPost("approval-pending")]
        public async Task<IActionResult> GetApprovalPending([FromBody] GetProjeApprovalPendingQueryRequest request)
        {
            try
            {
                // SIMPLIFIED WORKFLOW: Force the approval type to BirimMuduru for the simplified workflow
                request.OnayTuru = EnumProjeOnayTuru.BirimMuduru;

                _logger.LogInformation("Getting pending approval projects for user {UserId} with approval type {OnayTuru}",
                    request.UserId, request.OnayTuru);
                var response = await _mediator.Send(request);

                _logger.LogInformation("Found {Count} projects pending approval", response.Projes?.Count ?? 0);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pending approval projects");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProjeCommandRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for project creation: {ModelState}",
                        string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                    return BadRequest(ModelState);
                }

                // Validate required fields
                if (request.MusteriId <= 0)
                {
                    return BadRequest(new { message = "Müşteri seçimi zorunludur.", isSuccess = false });
                }

                if (request.SirketId <= 0)
                {
                    return BadRequest(new { message = "Şirket seçimi zorunludur.", isSuccess = false });
                }

                if (string.IsNullOrWhiteSpace(request.ProjeKod))
                {
                    return BadRequest(new { message = "Proje kodu zorunludur.", isSuccess = false });
                }

                if (string.IsNullOrWhiteSpace(request.ProjeAdi))
                {
                    return BadRequest(new { message = "Proje adı zorunludur.", isSuccess = false });
                }

                _logger.LogInformation("Creating new project with code {ProjeKod}, name {ProjeAdi}, customer {MusteriId}, company {SirketId}",
                    request.ProjeKod, request.ProjeAdi, request.MusteriId, request.SirketId);

                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    _logger.LogWarning("Failed to create project with code {ProjeKod}", request.ProjeKod);
                    return BadRequest(new
                    {
                        message = "Proje oluşturulamadı. Müşteri ve şirket referanslarının var olduğunu doğrulayın.",
                        isSuccess = false
                    });
                }

                _logger.LogInformation("Project created successfully with ID: {Id}, Code: {ProjeKod}",
                    response.Id, request.ProjeKod);
                return Ok(new
                {
                    isSuccess = true,
                    id = response.Id,
                    message = "Proje başarıyla oluşturuldu ve varsayılan klasör yapısı oluşturuldu."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating project with code {ProjeKod}", request?.ProjeKod);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateProjeCommandRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for project update: {ModelState}",
                        string.Join(", ", ModelState.Values.SelectMany(v => v.Errors).Select(e => e.ErrorMessage)));
                    return BadRequest(ModelState);
                }

                // Validate required fields
                if (request.Id <= 0)
                {
                    return BadRequest(new { message = "Geçerli bir proje ID gereklidir.", isSuccess = false });
                }

                if (request.MusteriId <= 0)
                {
                    return BadRequest(new { message = "Müşteri seçimi zorunludur.", isSuccess = false });
                }

                if (request.SirketId <= 0)
                {
                    return BadRequest(new { message = "Şirket seçimi zorunludur.", isSuccess = false });
                }

                if (string.IsNullOrWhiteSpace(request.ProjeKod))
                {
                    return BadRequest(new { message = "Proje kodu zorunludur.", isSuccess = false });
                }

                if (string.IsNullOrWhiteSpace(request.ProjeAdi))
                {
                    return BadRequest(new { message = "Proje adı zorunludur.", isSuccess = false });
                }

                _logger.LogInformation("Updating project with ID {Id}, code {ProjeKod}, customer {MusteriId}, company {SirketId}",
                    request.Id, request.ProjeKod, request.MusteriId, request.SirketId);
                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    _logger.LogWarning("Failed to update project with ID {Id}", request.Id);
                    return BadRequest(new
                    {
                        message = "Proje güncellenemedi. Var olduğunu ve doğru durumda olduğunu doğrulayın.",
                        isSuccess = false
                    });
                }

                _logger.LogInformation("Project updated successfully with ID: {Id}", request.Id);
                return Ok(new { isSuccess = true, message = "Proje başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating project with ID {Id}", request?.Id);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("send-to-approval")]
        public async Task<IActionResult> SendToApproval([FromBody] SendToApprovalCommandRequest request)
        {
            try
            {
                if (request.ProjeId <= 0)
                {
                    return BadRequest(new { message = "Geçerli bir proje ID gereklidir.", isSuccess = false });
                }

                _logger.LogInformation("Sending project with ID {ProjeId} for approval", request.ProjeId);
                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    _logger.LogWarning("Failed to send project with ID {ProjeId} for approval", request.ProjeId);
                    return BadRequest(new
                    {
                        message = "Proje onaya gönderilemedi. Var olduğunu ve doğru durumda olduğunu doğrulayın.",
                        isSuccess = false
                    });
                }

                _logger.LogInformation("Project with ID {ProjeId} successfully sent for approval", request.ProjeId);
                return Ok(new { isSuccess = true, message = "Proje başarıyla Teknik Ofis Müdürü onayına gönderildi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending project with ID {ProjeId} for approval", request?.ProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("approve")]
        public async Task<IActionResult> Approve([FromBody] ApproveProjeCommandRequest request)
        {
            try
            {
                if (request.ProjeId <= 0)
                {
                    return BadRequest(new { message = "Geçerli bir proje ID gereklidir.", isSuccess = false });
                }

                if (request.OnaylayanId <= 0)
                {
                    return BadRequest(new { message = "Geçerli bir onaylayan ID gereklidir.", isSuccess = false });
                }

                // SIMPLIFIED WORKFLOW: Force approval type to BirimMuduru for simplified workflow
                request.OnayTuru = EnumProjeOnayTuru.BirimMuduru;

                _logger.LogInformation("Processing approval for project with ID {ProjeId}, approved: {IsApproved}, approver: {OnaylayanId}",
                    request.ProjeId, request.IsApproved, request.OnaylayanId);

                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    _logger.LogWarning("Failed to process approval for project with ID {ProjeId}", request.ProjeId);
                    return BadRequest(new
                    {
                        message = "Proje onay/red işlemi başarısız. Var olduğunu ve doğru durumda olduğunu doğrulayın.",
                        isSuccess = false
                    });
                }

                string resultMessage = request.IsApproved
                    ? "Proje başarıyla onaylandı."
                    : "Proje reddedildi.";

                _logger.LogInformation("Project approval processed successfully for ID {ProjeId}, result: {IsApproved}",
                    request.ProjeId, request.IsApproved);

                return Ok(new { isSuccess = true, message = resultMessage });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error processing approval for project with ID {ProjeId}", request?.ProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("durum-options")]
        public IActionResult GetStatusOptions()
        {
            try
            {
                var statusOptions = Enum.GetValues(typeof(EnumProjeDurum))
                    .Cast<EnumProjeDurum>()
                    .Select(status => new
                    {
                        id = (byte)status,
                        name = GetStatusDisplayName(status)
                    })
                    .ToList();

                return Ok(statusOptions);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting project status options");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("document-types")]
        public IActionResult GetDocumentTypes()
        {
            try
            {
                var documentTypes = Enum.GetValues(typeof(EnumProjeDokumanTuru))
                    .Cast<EnumProjeDokumanTuru>()
                    .Select(type => new
                    {
                        id = (byte)type,
                        name = GetDocumentTypeDisplayName(type)
                    })
                    .ToList();

                return Ok(documentTypes);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting document type options");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        // Helper method to get display name for project status
        private string GetStatusDisplayName(EnumProjeDurum status)
        {
            return status switch
            {
                EnumProjeDurum.Taslak => "Taslak",
                EnumProjeDurum.OnayBekliyor => "Onay Bekliyor",
                EnumProjeDurum.BirimMuduruOnayBekliyor => "Teknik Ofis Müdürü Onayını Bekliyor",
                EnumProjeDurum.UstYonetimOnayBekliyor => "Üst Yönetim Onayı Bekliyor",
                EnumProjeDurum.Onaylandi => "Onaylandı",
                EnumProjeDurum.Reddedildi => "Reddedildi",
                EnumProjeDurum.Tamamlandi => "Tamamlandı",
                EnumProjeDurum.IptalEdildi => "İptal Edildi",
                _ => status.ToString()
            };
        }

        // Helper method to get display name for document type
        private string GetDocumentTypeDisplayName(EnumProjeDokumanTuru documentType)
        {
            return documentType switch
            {
                EnumProjeDokumanTuru.Ihale => "İhale",
                EnumProjeDokumanTuru.SartnameVeProjeler => "Şartname ve Projeler",
                EnumProjeDokumanTuru.Kesif => "Keşif",
                EnumProjeDokumanTuru.Sozlesme => "Sözleşme",
                EnumProjeDokumanTuru.YerTeslim => "Yer Teslim",
                EnumProjeDokumanTuru.IsProgrami => "İş Programı",
                EnumProjeDokumanTuru.Hakedis => "Hakediş",
                EnumProjeDokumanTuru.GenelIsTakibi => "Genel İş Takibi",
                EnumProjeDokumanTuru.Raporlar => "Raporlar",
                EnumProjeDokumanTuru.GelenYazi => "Gelen Yazı",
                EnumProjeDokumanTuru.GidenYazi => "Giden Yazı",
                EnumProjeDokumanTuru.Taseronlar => "Taşeronlar",
                EnumProjeDokumanTuru.Diger => "Diğer",
                _ => documentType.ToString()
            };
        }
    }
}