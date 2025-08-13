// src\Presentation\Bilicisoft.Ozerka.OfferApp.WebAPI\Controllers\PozMetrajHesaplamaController.cs
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.CreatePozMetrajHesaplama;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.UpdatePozMetrajHesaplama;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.DeletePozMetrajHesaplama;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Commands.BulkSavePozMetrajHesaplama;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Queries.GetPozMetrajHesaplamasByPozMetrajId;
using Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajHesaplamas.Queries.GetPozMetrajHesaplamaById;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PozMetrajHesaplamaController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IPozMetrajHesaplamaService _pozMetrajHesaplamaService;
        private readonly ILogger<PozMetrajHesaplamaController> _logger;

        public PozMetrajHesaplamaController(
            IMediator mediator,
            IPozMetrajHesaplamaService pozMetrajHesaplamaService,
            ILogger<PozMetrajHesaplamaController> logger)
        {
            _mediator = mediator;
            _pozMetrajHesaplamaService = pozMetrajHesaplamaService;
            _logger = logger;
        }

        // GET: api/PozMetrajHesaplama/by-pozmetraj/{pozMetrajId}
        [HttpGet("by-pozmetraj/{pozMetrajId}")]
        public async Task<IActionResult> GetByPozMetrajId(long pozMetrajId)
        {
            try
            {
                _logger.LogInformation("Getting calculations for PozMetraj ID: {PozMetrajId}", pozMetrajId);

                var request = new GetPozMetrajHesaplamasByPozMetrajIdQueryRequest
                {
                    PozMetrajId = pozMetrajId
                };

                var response = await _mediator.Send(request);

                _logger.LogInformation("Found {Count} calculations for PozMetraj ID: {PozMetrajId}",
                    response.Hesaplamalar?.Count ?? 0, pozMetrajId);

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting calculations for PozMetraj ID: {PozMetrajId}", pozMetrajId);
                return StatusCode(500, new
                {
                    hesaplamalar = new List<object>(),
                    toplamMiktar = 0,
                    isSuccess = false,
                    errorMessage = ex.Message
                });
            }
        }

        // GET: api/PozMetrajHesaplama/{id}
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var request = new GetPozMetrajHesaplamaByIdQueryRequest
                {
                    Id = id
                };

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting calculation by ID: {Id}", id);
                return StatusCode(500, new
                {
                    hesaplama = (object)null,
                    isSuccess = false,
                    errorMessage = ex.Message
                });
            }
        }

        // POST: api/PozMetrajHesaplama
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePozMetrajHesaplamaCommandRequest request)
        {
            try
            {
                _logger.LogInformation("Creating calculation for PozMetraj ID: {PozMetrajId}", request.PozMetrajId);

                if (!ModelState.IsValid)
                {
                    return BadRequest(new CreatePozMetrajHesaplamaCommandResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "Geçersiz model verisi"
                    });
                }

                var response = await _mediator.Send(request);

                if (response.IsSuccess)
                {
                    _logger.LogInformation("Successfully created calculation with ID: {Id}", response.Id);
                }
                else
                {
                    _logger.LogWarning("Failed to create calculation: {ErrorMessage}", response.ErrorMessage);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating calculation for PozMetraj ID: {PozMetrajId}", request.PozMetrajId);
                return Ok(new CreatePozMetrajHesaplamaCommandResponse
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                });
            }
        }

        // PUT: api/PozMetrajHesaplama
        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdatePozMetrajHesaplamaCommandRequest request)
        {
            try
            {
                _logger.LogInformation("Updating calculation ID: {Id}", request.Id);

                if (!ModelState.IsValid)
                {
                    return BadRequest(new UpdatePozMetrajHesaplamaCommandResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "Geçersiz model verisi"
                    });
                }

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating calculation ID: {Id}", request.Id);
                return Ok(new UpdatePozMetrajHesaplamaCommandResponse
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                });
            }
        }

        // DELETE: api/PozMetrajHesaplama/{id}
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                _logger.LogInformation("Deleting calculation ID: {Id}", id);

                var request = new DeletePozMetrajHesaplamaCommandRequest
                {
                    Id = id
                };

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting calculation ID: {Id}", id);
                return Ok(new DeletePozMetrajHesaplamaCommandResponse
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                });
            }
        }

        // Critical bulk save endpoint
        [HttpPost("bulk-save")]
        public async Task<IActionResult> BulkSave([FromBody] BulkSavePozMetrajHesaplamaCommandRequest request)
        {
            try
            {
                _logger.LogInformation("Bulk saving {Count} calculations for PozMetraj ID: {PozMetrajId}",
                    request.Hesaplamalar?.Count ?? 0, request.PozMetrajId);

                // Enhanced validation
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for bulk save");
                    return BadRequest(new BulkSavePozMetrajHesaplamaCommandResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "Geçersiz model verisi"
                    });
                }

                if (request.PozMetrajId <= 0)
                {
                    _logger.LogWarning("Invalid PozMetraj ID: {PozMetrajId}", request.PozMetrajId);
                    return BadRequest(new BulkSavePozMetrajHesaplamaCommandResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "Geçersiz PozMetraj ID"
                    });
                }

                if (request.Hesaplamalar == null || request.Hesaplamalar.Count == 0)
                {
                    _logger.LogWarning("No calculations provided for bulk save");
                    return BadRequest(new BulkSavePozMetrajHesaplamaCommandResponse
                    {
                        IsSuccess = false,
                        ErrorMessage = "En az bir hesaplama gereklidir"
                    });
                }

                var response = await _mediator.Send(request);

                if (response.IsSuccess)
                {
                    _logger.LogInformation("Successfully bulk saved calculations for PozMetraj ID: {PozMetrajId}, Calculated Miktar: {Miktar}",
                        request.PozMetrajId, response.CalculatedMiktar);
                }
                else
                {
                    _logger.LogWarning("Failed to bulk save calculations: {ErrorMessage}", response.ErrorMessage);
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk saving calculations for PozMetraj ID: {PozMetrajId}", request.PozMetrajId);
                return Ok(new BulkSavePozMetrajHesaplamaCommandResponse
                {
                    IsSuccess = false,
                    ErrorMessage = ex.Message
                });
            }
        }

        // DELETE: api/PozMetrajHesaplama/by-pozmetraj/{pozMetrajId}
        [HttpDelete("by-pozmetraj/{pozMetrajId}")]
        public async Task<IActionResult> DeleteByPozMetrajId(long pozMetrajId)
        {
            try
            {
                _logger.LogInformation("Deleting all calculations for PozMetraj ID: {PozMetrajId}", pozMetrajId);

                var result = await _pozMetrajHesaplamaService.DeleteByPozMetrajIdAsync(pozMetrajId, default);
                return Ok(new { isSuccess = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting calculations for PozMetraj ID: {PozMetrajId}", pozMetrajId);
                return Ok(new { isSuccess = false, errorMessage = ex.Message });
            }
        }

        // GET: api/PozMetrajHesaplama/calculate-miktar/{pozMetrajId}
        [HttpGet("calculate-miktar/{pozMetrajId}")]
        public async Task<IActionResult> CalculateMiktar(long pozMetrajId)
        {
            try
            {
                var miktar = await _pozMetrajHesaplamaService.CalculateTotalMiktarAsync(pozMetrajId, default);
                return Ok(new { toplamMiktar = miktar, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error calculating miktar for PozMetraj ID: {PozMetrajId}", pozMetrajId);
                return Ok(new { toplamMiktar = 0, isSuccess = false, errorMessage = ex.Message });
            }
        }

        // POST: api/PozMetrajHesaplama/reorder
        [HttpPost("reorder")]
        public async Task<IActionResult> Reorder([FromBody] ReorderRequest request)
        {
            try
            {
                var result = await _pozMetrajHesaplamaService.ReorderAsync(request.PozMetrajId, request.OrderedIds, default);
                return Ok(new { isSuccess = result });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error reordering calculations for PozMetraj ID: {PozMetrajId}", request.PozMetrajId);
                return Ok(new { isSuccess = false, errorMessage = ex.Message });
            }
        }

        // POST: api/PozMetrajHesaplama/update-pozmetraj-miktar/{pozMetrajId}
        [HttpPost("update-pozmetraj-miktar/{pozMetrajId}")]
        public async Task<IActionResult> UpdatePozMetrajMiktar(long pozMetrajId)
        {
            try
            {
                var result = await _pozMetrajHesaplamaService.UpdatePozMetrajMiktarAsync(pozMetrajId, default);
                var calculatedMiktar = await _pozMetrajHesaplamaService.CalculateTotalMiktarAsync(pozMetrajId, default);

                return Ok(new
                {
                    isSuccess = result,
                    calculatedMiktar = calculatedMiktar
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating PozMetraj miktar for ID: {PozMetrajId}", pozMetrajId);
                return Ok(new { isSuccess = false, errorMessage = ex.Message });
            }
        }
    }

    public class ReorderRequest
    {
        public long PozMetrajId { get; set; }
        public List<long> OrderedIds { get; set; } = new();
    }
}