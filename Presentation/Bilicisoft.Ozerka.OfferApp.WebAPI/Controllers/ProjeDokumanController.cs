using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Commands.UploadProjeDokuman;
using Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Commands.DeleteProjeDokuman;
using Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Commands.CreateKlasor;
using Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Commands.DeleteKlasor;
using Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Queries.GetProjeDokumansByProjeId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Queries.GetKlasorYapi;
using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Microsoft.Extensions.Logging;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Projes;
using System.Collections.Generic;
using System.IO;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjeDokumanController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ProjeDokumanController> _logger;
        private readonly IProjeDokumanService _projeDokumanService;

        public ProjeDokumanController(
            IMediator mediator,
            ILogger<ProjeDokumanController> logger,
            IProjeDokumanService projeDokumanService)
        {
            _mediator = mediator;
            _logger = logger;
            _projeDokumanService = projeDokumanService;
        }

        [HttpPost("byProje")]
        public async Task<IActionResult> GetByProjeId([FromBody] GetProjeDokumansByProjeIdQueryRequest request)
        {
            try
            {
                if (request == null || request.ProjeId <= 0)
                {
                    return BadRequest(new { success = false, message = "Geçersiz proje ID" });
                }

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting documents for project ID {ProjeId}", request?.ProjeId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "Dokümanlar alınırken bir hata oluştu" });
            }
        }

        [HttpGet("klasor-yapi/{projeId}")]
        public async Task<IActionResult> GetKlasorYapi(long projeId)
        {
            try
            {
                if (projeId <= 0)
                {
                    return BadRequest(new { success = false, message = "Geçersiz proje ID" });
                }

                var request = new GetKlasorYapiQueryRequest { ProjeId = projeId };
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting folder structure for project ID {ProjeId}", projeId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "Klasör yapısı alınırken bir hata oluştu" });
            }
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] long projeId, [FromForm] EnumProjeDokumanTuru dokumanTuru, [FromForm] string klasorYolu)
        {
            try
            {
                if (projeId <= 0)
                {
                    return BadRequest(new { success = false, message = "Geçersiz proje ID" });
                }

                if (file == null || file.Length == 0)
                {
                    return BadRequest(new { success = false, message = "Dosya gereklidir" });
                }

                var folders = await _mediator.Send(new GetKlasorYapiQueryRequest { ProjeId = projeId });

                if (!string.IsNullOrEmpty(klasorYolu))
                {
                    var targetFolder = FindFolderByPath(folders.Klasorler, klasorYolu);
                    if (targetFolder != null && targetFolder.HasSubfolders)
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "Bu klasöre dosya yüklenemez çünkü alt klasörler içeriyor. Dosyalar sadece en alt düzeydeki klasörlere yüklenebilir."
                        });
                    }
                }

                var request = new UploadProjeDokumanCommandRequest
                {
                    ProjeId = projeId,
                    File = file,
                    DokumanTuru = dokumanTuru,
                    KlasorYolu = klasorYolu ?? ""
                };

                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return BadRequest(new { success = false, message = "Doküman yüklenemedi" });
                }

                return Ok(new
                {
                    success = true,
                    id = response.Id,
                    message = "Doküman başarıyla yüklendi",
                    fileName = file.FileName
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading document for project ID {ProjeId}", projeId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "Doküman yüklenirken bir hata oluştu" });
            }
        }

        [HttpGet("download/{id}")]
        public async Task<IActionResult> Download(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { success = false, message = "Geçersiz doküman ID" });
                }

                var (success, fileData, fileName, contentType) = await _projeDokumanService.DownloadProjeDokumanAsync(id, HttpContext.RequestAborted);

                if (!success || fileData == null)
                {
                    return NotFound(new { success = false, message = "Doküman bulunamadı" });
                }

                return File(fileData, contentType ?? "application/octet-stream", fileName);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error downloading document with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "Doküman indirilirken bir hata oluştu" });
            }
        }

        [HttpGet("preview/{id}")]
        public async Task<IActionResult> Preview(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { success = false, message = "Geçersiz doküman ID" });
                }

                var (success, fileData, fileName, contentType) = await _projeDokumanService.PreviewProjeDokumanAsync(id, HttpContext.RequestAborted);

                if (!success || fileData == null)
                {
                    return NotFound(new { success = false, message = "Doküman bulunamadı" });
                }

                // Set cache headers for better performance
                Response.Headers.Add("Cache-Control", "public, max-age=3600");
                Response.Headers.Add("Content-Disposition", "inline");

                return File(fileData, contentType ?? "application/octet-stream");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error previewing document with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "Doküman önizlenirken bir hata oluştu" });
            }
        }

        [HttpGet("thumbnail/{id}")]
        public async Task<IActionResult> GetThumbnail(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { success = false, message = "Geçersiz doküman ID" });
                }

                var (success, dokuman) = await _projeDokumanService.GetProjeDokumanByIdAsync(id, HttpContext.RequestAborted);

                if (!success || dokuman?.Dokuman == null)
                {
                    return NotFound(new { success = false, message = "Doküman bulunamadı" });
                }

                var contentType = dokuman.Dokuman.Type?.ToLower();
                var fileName = dokuman.Dokuman.Ad?.ToLower();

                if (IsImageFile(contentType, fileName))
                {
                    byte[] fileData = Convert.FromBase64String(dokuman.Dokuman.Base64String);

                    // Set cache headers for thumbnails
                    Response.Headers.Add("Cache-Control", "public, max-age=86400"); // 24 hours

                    return File(fileData, contentType ?? "image/jpeg");
                }

                return NotFound(new { success = false, message = "Doküman için thumbnail oluşturulamadı" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting thumbnail for document with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "Thumbnail alınırken bir hata oluştu" });
            }
        }

        // NEW: Get document data with authentication for frontend
        [HttpGet("data/{id}")]
        public async Task<IActionResult> GetDocumentData(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { success = false, message = "Geçersiz doküman ID" });
                }

                var (success, fileData, fileName, contentType) = await _projeDokumanService.PreviewProjeDokumanAsync(id, HttpContext.RequestAborted);

                if (!success || fileData == null)
                {
                    return NotFound(new { success = false, message = "Doküman bulunamadı" });
                }

                var base64Data = Convert.ToBase64String(fileData);
                var dataUrl = $"data:{contentType};base64,{base64Data}";

                return Ok(new
                {
                    success = true,
                    dataUrl = dataUrl,
                    fileName = fileName,
                    contentType = contentType,
                    size = fileData.Length
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting document data for ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "Doküman verisi alınırken bir hata oluştu" });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new { success = false, message = "Geçersiz doküman ID" });
                }

                var request = new DeleteProjeDokumanCommandRequest { Id = id };
                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return NotFound(new { success = false, message = "Doküman bulunamadı veya silinemedi" });
                }

                return Ok(new { success = true, message = "Doküman başarıyla silindi" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting document with ID {Id}", id);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "Doküman silinirken bir hata oluştu" });
            }
        }

        [HttpPost("create-klasor")]
        public async Task<IActionResult> CreateKlasor([FromBody] CreateKlasorCommandRequest request)
        {
            try
            {
                if (request == null || request.ProjeId <= 0)
                {
                    return BadRequest(new { success = false, message = "Geçersiz proje ID" });
                }

                if (string.IsNullOrEmpty(request.KlasorAdi))
                {
                    return BadRequest(new { success = false, message = "Klasör adı gereklidir" });
                }

                if (!string.IsNullOrEmpty(request.KlasorYolu))
                {
                    var folders = await _mediator.Send(new GetKlasorYapiQueryRequest { ProjeId = request.ProjeId });
                    var parentFolder = FindFolderByPath(folders.Klasorler, request.KlasorYolu);

                    if (parentFolder != null && parentFolder.HasFiles)
                    {
                        return BadRequest(new
                        {
                            success = false,
                            message = "Ebeveyn klasör dosya içeriyor ve alt klasör oluşturulamaz. Önce dosyaları başka bir klasöre taşıyın."
                        });
                    }
                }

                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return BadRequest(new
                    {
                        success = false,
                        message = "Klasör oluşturulamadı. Klasör zaten mevcut olabilir veya ebeveyn klasör bulunamıyor."
                    });
                }

                return Ok(new { success = true, message = "Klasör başarıyla oluşturuldu" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating folder for project ID {ProjeId}", request?.ProjeId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "Klasör oluşturulurken bir hata oluştu" });
            }
        }

        [HttpPost("delete-klasor")]
        public async Task<IActionResult> DeleteKlasor([FromBody] DeleteKlasorCommandRequest request)
        {
            try
            {
                if (request == null || request.ProjeId <= 0)
                {
                    return BadRequest(new { success = false, message = "Geçersiz proje ID" });
                }

                if (string.IsNullOrEmpty(request.KlasorYolu))
                {
                    return BadRequest(new { success = false, message = "Klasör yolu gereklidir" });
                }

                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return NotFound(new { success = false, message = "Klasör bulunamadı veya silinemedi" });
                }

                return Ok(new { success = true, message = "Klasör başarıyla silindi" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting folder for project ID {ProjeId}", request?.ProjeId);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "Klasör silinirken bir hata oluştu" });
            }
        }

        [HttpGet("validate-upload/{projeId}")]
        public async Task<IActionResult> ValidateUploadLocation(long projeId, [FromQuery] string klasorYolu)
        {
            try
            {
                if (projeId <= 0)
                {
                    return BadRequest(new { success = false, message = "Geçersiz proje ID" });
                }

                var folders = await _mediator.Send(new GetKlasorYapiQueryRequest { ProjeId = projeId });

                if (string.IsNullOrEmpty(klasorYolu))
                {
                    bool hasSubfolders = folders.Klasorler.Any();

                    if (hasSubfolders)
                    {
                        return Ok(new
                        {
                            isValid = false,
                            message = "Kök dizine dosya yükleyemezsiniz çünkü alt klasörler içeriyor."
                        });
                    }

                    return Ok(new { isValid = true });
                }
                else
                {
                    var targetFolder = FindFolderByPath(folders.Klasorler, klasorYolu);

                    if (targetFolder == null)
                    {
                        return Ok(new
                        {
                            isValid = false,
                            message = "Belirtilen klasör bulunamadı."
                        });
                    }

                    if (targetFolder.HasSubfolders)
                    {
                        return Ok(new
                        {
                            isValid = false,
                            message = "Bu klasöre dosya yüklyemezsiniz çünkü alt klasörler içeriyor."
                        });
                    }

                    return Ok(new { isValid = true });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating upload location for project ID {ProjeId}, folder {KlasorYolu}", projeId, klasorYolu);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "Yükleme konumu doğrulanırken bir hata oluştu" });
            }
        }

        [HttpGet("validate-subfolder/{projeId}")]
        public async Task<IActionResult> ValidateSubfolderCreation(long projeId, [FromQuery] string klasorYolu)
        {
            try
            {
                if (projeId <= 0)
                {
                    return BadRequest(new { success = false, message = "Geçersiz proje ID" });
                }

                var folders = await _mediator.Send(new GetKlasorYapiQueryRequest { ProjeId = projeId });

                if (string.IsNullOrEmpty(klasorYolu))
                {
                    return Ok(new { isValid = true });
                }
                else
                {
                    var parentFolder = FindFolderByPath(folders.Klasorler, klasorYolu);

                    if (parentFolder == null)
                    {
                        return Ok(new
                        {
                            isValid = false,
                            message = "Belirtilen üst klasör bulunamadı."
                        });
                    }

                    if (parentFolder.HasFiles)
                    {
                        return Ok(new
                        {
                            isValid = false,
                            message = "Bu klasöre alt klasör ekleyemezsiniz çünkü dosya içeriyor."
                        });
                    }

                    return Ok(new { isValid = true });
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error validating subfolder creation for project ID {ProjeId}, parent folder {KlasorYolu}", projeId, klasorYolu);
                return StatusCode(StatusCodes.Status500InternalServerError,
                    new { success = false, message = "Alt klasör oluşturma doğrulanırken bir hata oluştu" });
            }
        }

        private DokumanKlasorVM FindFolderByPath(List<DokumanKlasorVM> folders, string folderPath)
        {
            foreach (var folder in folders)
            {
                if (folder.KlasorYolu == folderPath)
                {
                    return folder;
                }

                var result = FindFolderByPath(folder.AltKlasorler, folderPath);
                if (result != null)
                {
                    return result;
                }
            }

            return null;
        }

        private bool IsImageFile(string contentType, string fileName)
        {
            if (!string.IsNullOrEmpty(contentType))
            {
                return contentType.StartsWith("image/");
            }

            if (!string.IsNullOrEmpty(fileName))
            {
                var extension = Path.GetExtension(fileName).ToLower();
                return extension == ".jpg" || extension == ".jpeg" || extension == ".png" ||
                       extension == ".gif" || extension == ".bmp" || extension == ".webp";
            }

            return false;
        }
    }
}