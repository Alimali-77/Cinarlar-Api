using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Commands.CreatePoz;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Commands.UpdatePoz;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Commands.UpdateBulkPrices;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozByKod;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using System.Threading.Tasks;
using System;
using Microsoft.Extensions.Logging;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class PozController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IPozService _pozService;
        private readonly ILogger<PozController> _logger;

        public PozController(IMediator mediator, IPozService pozService, ILogger<PozController> logger)
        {
            _mediator = mediator;
            _pozService = pozService;
            _logger = logger;
        }

        [HttpPost("filter")]
        public async Task<IActionResult> GetFilter([FromBody] GetPozFilterQueryRequest request)
        {
            try
            {
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting filtered pozs");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                var request = new GetPozByIdQueryRequest { Id = id };
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting poz by ID {Id}", id);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("by-kod/{pozNo}")]
        public async Task<IActionResult> GetByKod(string pozNo, [FromQuery] long? pozKitabiId = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(pozNo))
                {
                    return BadRequest(new
                    {
                        message = "Poz kodu boş olamaz.",
                        isSuccess = false,
                        poz = (object)null,
                        isFound = false
                    });
                }

                var request = new GetPozByKodQueryRequest
                {
                    PozNo = pozNo.Trim(),
                    PozKitabiId = pozKitabiId
                };

                var response = await _mediator.Send(request);

                return Ok(new
                {
                    poz = response.Poz,
                    isFound = response.IsFound,
                    message = response.Message,
                    isSuccess = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting poz by kod {PozNo}", pozNo);
                return StatusCode(500, new
                {
                    errorMessage = ex.Message,
                    statusCode = 500,
                    isSuccess = false,
                    poz = (object)null,
                    isFound = false,
                    message = "Poz arama işlemi sırasında hata oluştu."
                });
            }
        }

        [HttpPost("search-by-kod")]
        public async Task<IActionResult> SearchByKod([FromBody] GetPozByKodQueryRequest request)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(request.PozNo))
                {
                    return BadRequest(new
                    {
                        message = "Poz kodu boş olamaz.",
                        isSuccess = false,
                        poz = (object)null,
                        isFound = false
                    });
                }

                request.PozNo = request.PozNo.Trim();

                var response = await _mediator.Send(request);

                return Ok(new
                {
                    poz = response.Poz,
                    isFound = response.IsFound,
                    message = response.Message,
                    isSuccess = true
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error searching poz by kod {PozNo}", request.PozNo);
                return StatusCode(500, new
                {
                    errorMessage = ex.Message,
                    statusCode = 500,
                    isSuccess = false,
                    poz = (object)null,
                    isFound = false,
                    message = "Poz arama işlemi sırasında hata oluştu."
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreatePozCommandRequest request)
        {
            try
            {
                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return BadRequest(new { message = "Poz oluşturulamadı. Tüm referansları kontrol edin.", isSuccess = false });
                }

                return Ok(new
                {
                    isSuccess = true,
                    id = response.Id,
                    message = "Poz başarıyla oluşturuldu."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating poz");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdatePozCommandRequest request)
        {
            try
            {
                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return BadRequest(new { message = "Poz güncellenemedi.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "Poz başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating poz");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("update-bulk-prices")]
        public async Task<IActionResult> UpdateBulkPrices([FromBody] UpdateBulkPricesCommandRequest request)
        {
            try
            {
                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return BadRequest(new { message = "Toplu fiyat güncellemesi başarısız.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "Fiyatlar başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating bulk prices");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("by-isgrubu/{isGrubuId}")]
        public async Task<IActionResult> GetByIsGrubu(long isGrubuId, [FromQuery] bool includeChildren = false)
        {
            try
            {
                var pozs = await _pozService.GetByIsGrubuIdAsync(isGrubuId, includeChildren, default);
                return Ok(new { pozs, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting pozs by IsGrubu ID {IsGrubuId}", isGrubuId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost("bulk-update-isgrubu")]
        public async Task<IActionResult> BulkUpdateIsGrubu([FromBody] BulkUpdateIsGrubuRequest request)
        {
            try
            {
                if (request.PozIds == null || !request.PozIds.Any())
                {
                    return BadRequest(new { message = "Seçilen poz bulunamadı.", isSuccess = false });
                }

                var isSuccess = await _pozService.BulkUpdateIsGrubuAsync(request.PozIds, request.IsGrubuId, default);

                if (!isSuccess)
                {
                    return BadRequest(new { message = "Toplu iş grubu güncellemesi başarısız.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "Pozların iş grubu başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error bulk updating IsGrubu for pozs");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("count-by-isgrubu/{isGrubuId}")]
        public async Task<IActionResult> GetCountByIsGrubu(long isGrubuId, [FromQuery] bool includeChildren = false)
        {
            try
            {
                var count = await _pozService.GetCountByIsGrubuAsync(isGrubuId, includeChildren, default);
                return Ok(new { count, includeChildren, isSuccess = true });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting poz count by IsGrubu ID {IsGrubuId}", isGrubuId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }
    }

    public class BulkUpdateIsGrubuRequest
    {
        public List<long> PozIds { get; set; } = new List<long>();
        public long? IsGrubuId { get; set; }
    }
}