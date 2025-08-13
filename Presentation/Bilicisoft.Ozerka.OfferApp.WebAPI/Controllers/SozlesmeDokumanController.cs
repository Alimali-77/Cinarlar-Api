using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SozlesmeDokumans.Commands.UploadSozlesmeDokuman;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SozlesmeDokumans.Commands.DeleteSozlesmeDokuman;
using Bilicisoft.Ozerka.OfferApp.Application.Features.SozlesmeDokumans.Queries.GetSozlesmeDokumansBySozlesmeId;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class SozlesmeDokumanController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<SozlesmeDokumanController> _logger;

        public SozlesmeDokumanController(IMediator mediator, ILogger<SozlesmeDokumanController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("bySozlesme/{sozlesmeId}")]
        public async Task<IActionResult> GetBySozlesmeId(long sozlesmeId)
        {
            try
            {
                var request = new GetSozlesmeDokumansBySozlesmeIdQueryRequest { SozlesmeId = sozlesmeId };
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting sozlesme dokumans by sozlesme id: {SozlesmeId}", sozlesmeId);
                return BadRequest($"Sözleşme dokümanları alınamadı: {ex.Message}");
            }
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] long sozlesmeId, [FromForm] EnumSozlesmeDokumanTuru dokumanTuru)
        {
            try
            {
                if (file == null || file.Length == 0)
                    return BadRequest("Dosya seçilmesi zorunludur.");

                var request = new UploadSozlesmeDokumanCommandRequest
                {
                    SozlesmeId = sozlesmeId,
                    File = file,
                    DokumanTuru = dokumanTuru
                };

                var response = await _mediator.Send(request);

                if (response.IsSuccess)
                    return Ok(new { message = "Doküman başarıyla yüklendi.", id = response.Id, isSuccess = true });

                return BadRequest(new { message = "Doküman yüklenemedi.", isSuccess = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error uploading sozlesme dokuman");
                return BadRequest(new { message = $"Doküman yüklenemedi: {ex.Message}", isSuccess = false });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                var request = new DeleteSozlesmeDokumanCommandRequest { Id = id };
                var response = await _mediator.Send(request);

                if (response.IsSuccess)
                    return Ok(new { message = "Doküman başarıyla silindi.", isSuccess = true });

                return BadRequest(new { message = "Doküman silinemedi.", isSuccess = false });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting sozlesme dokuman: {Id}", id);
                return BadRequest(new { message = $"Doküman silinemedi: {ex.Message}", isSuccess = false });
            }
        }
    }
}