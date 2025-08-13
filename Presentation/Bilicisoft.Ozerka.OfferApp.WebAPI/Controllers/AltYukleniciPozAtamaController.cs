// src\Presentation\Bilicisoft.Ozerka.OfferApp.WebAPI\Controllers\AltYukleniciPozAtamaController.cs
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Commands.AssignPozToAltYuklenici;
using Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Commands.RemovePozFromAltYuklenici;
using Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Queries.GetAltYukleniciPozAtamasByAltYukleniciSozlesmeId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.AltYukleniciPozAtamas.Queries.GetPozMetrajWithoutAltYuklenici;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sozlesmes;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class AltYukleniciPozAtamaController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IAltYukleniciSozlesmeService _altYukleniciService;
        private readonly ILogger<AltYukleniciPozAtamaController> _logger;

        public AltYukleniciPozAtamaController(IMediator mediator, IAltYukleniciSozlesmeService altYukleniciService, ILogger<AltYukleniciPozAtamaController> logger)
        {
            _mediator = mediator;
            _altYukleniciService = altYukleniciService;
            _logger = logger;
        }

        [HttpGet("byAltYukleniciSozlesme/{altYukleniciSozlesmeId}")]
        public async Task<IActionResult> GetByAltYukleniciSozlesmeId(long altYukleniciSozlesmeId)
        {
            try
            {
                var request = new GetAltYukleniciPozAtamasByAltYukleniciSozlesmeIdQueryRequest { AltYukleniciSozlesmeId = altYukleniciSozlesmeId };
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting poz atamas by alt yuklenici sozlesme ID {Id}", altYukleniciSozlesmeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("filter")]
        public async Task<IActionResult> GetByFilter([FromBody] AltYukleniciPozAtamaFilterModel filterModel)
        {
            try
            {
                var pozAtamas = await _altYukleniciService.GetAltYukleniciPozAtamasByFilterAsync(filterModel, default);
                return Ok(new { pozAtamas, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting filtered poz atamas");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("pozMetrajWithoutAltYuklenici/{projeId}")]
        public async Task<IActionResult> GetPozMetrajWithoutAltYuklenici(long projeId)
        {
            try
            {
                var request = new GetPozMetrajWithoutAltYukleniciQueryRequest { ProjeId = projeId };
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting unassigned poz metraj for project {ProjeId}", projeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        // Partial assignment endpoint
        [HttpPost("assign-partial")]
        public async Task<IActionResult> AssignPartialPozToAltYuklenici([FromBody] PartialAssignmentRequest request)
        {
            try
            {
                if (request.Assignments == null || !request.Assignments.Any())
                {
                    return BadRequest(new { message = "En az bir poz ataması gereklidir.", isSuccess = false });
                }

                var isSuccess = await _altYukleniciService.AssignPartialPozToAltYukleniciAsync(
                    request.AltYukleniciSozlesmeId,
                    request.Assignments,
                    default);

                return Ok(new { isSuccess, message = isSuccess ? "Pozlar başarıyla atandı" : "Poz ataması başarısız" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning partial poz to alt yuklenici");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        // Update assigned poz endpoint
        [HttpPut("update-assigned/{pozAtamaId}")]
        public async Task<IActionResult> UpdateAssignedPoz(long pozAtamaId, [FromBody] UpdateAssignedPozModel model)
        {
            try
            {
                var isSuccess = await _altYukleniciService.UpdateAssignedPozAsync(
                    pozAtamaId,
                    model.Miktar,
                    model.BirimFiyat,
                    model.Notlar,
                    default);

                return Ok(new { isSuccess, message = isSuccess ? "Poz başarıyla güncellendi" : "Poz güncellenemedi" });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating assigned poz {PozAtamaId}", pozAtamaId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        //  Get available quantity endpoint
        [HttpGet("available-quantity/{pozMetrajId}")]
        public async Task<IActionResult> GetAvailableQuantity(long pozMetrajId)
        {
            try
            {
                var availableQuantity = await _altYukleniciService.GetAvailableQuantityAsync(pozMetrajId, default);
                return Ok(new { availableQuantity, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting available quantity for PozMetraj {PozMetrajId}", pozMetrajId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("assign")]
        public async Task<IActionResult> AssignPozToAltYuklenici([FromBody] AssignPozToAltYukleniciCommandRequest request)
        {
            try
            {
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error assigning poz to alt yuklenici");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpDelete("remove/{id}")]
        public async Task<IActionResult> RemovePozFromAltYuklenici(long id)
        {
            try
            {
                var request = new RemovePozFromAltYukleniciCommandRequest { AltYukleniciPozAtamaId = id };
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error removing poz from alt yuklenici with ID {Id}", id);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("isgrubu-summary/{altYukleniciSozlesmeId}")]
        public async Task<IActionResult> GetIsGrubuSummary(long altYukleniciSozlesmeId)
        {
            try
            {
                var summary = await _altYukleniciService.GetAltYukleniciIsGrubuSummaryAsync(altYukleniciSozlesmeId, default);
                return Ok(new { summary, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting IsGrubu summary for alt yuklenici sozlesme {Id}", altYukleniciSozlesmeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("bulk-update-isgrubu")]
        public async Task<IActionResult> BulkUpdateIsGrubu([FromBody] BulkUpdateAltYukleniciPozAtamaIsGrubuRequest request)
        {
            try
            {
                if (request.PozAtamaIds == null || !request.PozAtamaIds.Any())
                {
                    return BadRequest(new { message = "Seçilen poz atama bulunamadı.", isSuccess = false });
                }

                var isSuccess = await _altYukleniciService.BulkUpdateAltYukleniciPozAtamaIsGrubuAsync(request.PozAtamaIds, request.IsGrubuId, default);

                if (!isSuccess)
                {
                    return BadRequest(new { message = "Toplu iş grubu güncellemesi başarısız.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "Poz atamaların iş grubu başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk updating IsGrubu for poz atamas");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }
    }

    public class BulkUpdateAltYukleniciPozAtamaIsGrubuRequest
    {
        public List<long> PozAtamaIds { get; set; } = new List<long>();
        public long? IsGrubuId { get; set; }
    }
}