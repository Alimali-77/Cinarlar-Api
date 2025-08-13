using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Commands.CreateProjeYetkiliKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Commands.UpdateProjeYetkiliKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Commands.DeleteProjeYetkiliKisi;
using Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Queries.GetProjeYetkiliKisisByProjeId;
using Microsoft.Extensions.Logging;
using System;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using System.Linq;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class ProjeYetkiliKisiController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly ILogger<ProjeYetkiliKisiController> _logger;

        public ProjeYetkiliKisiController(IMediator mediator, ILogger<ProjeYetkiliKisiController> logger)
        {
            _mediator = mediator;
            _logger = logger;
        }

        [HttpGet("byProje/{projeId}")]
        public async Task<IActionResult> GetByProjeId(long projeId)
        {
            try
            {
                _logger.LogInformation("Getting authorized persons for project ID {ProjeId}", projeId);
                var request = new GetProjeYetkiliKisisByProjeIdQueryRequest { ProjeId = projeId };
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting authorized persons for project ID {ProjeId}", projeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProjeYetkiliKisiCommandRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for creating project authorized person");
                    return BadRequest(ModelState);
                }

                _logger.LogInformation("Creating new authorized person for project ID {ProjeId}, user ID {UserId}",
                    request.ProjeId, request.UserId);

                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    _logger.LogWarning("Failed to create authorized person for project ID {ProjeId}", request.ProjeId);
                    return BadRequest(new { message = "Proje yetkili kişisi oluşturulamadı. Referansların var olduğunu ve yineleme olmadığını doğrulayın.", isSuccess = false });
                }

                return Ok(new
                {
                    isSuccess = true,
                    id = response.Id,
                    message = "Proje yetkili kişisi başarıyla oluşturuldu."
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error creating authorized person for project ID {ProjeId}", request.ProjeId);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateProjeYetkiliKisiCommandRequest request)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    _logger.LogWarning("Invalid model state for updating project authorized person");
                    return BadRequest(ModelState);
                }

                _logger.LogInformation("Updating authorized person with ID {Id}", request.Id);
                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    _logger.LogWarning("Failed to update authorized person with ID {Id}", request.Id);
                    return BadRequest(new { message = "Proje yetkili kişisi güncellenemedi. Var olduğunu doğrulayın.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "Proje yetkili kişisi başarıyla güncellendi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error updating authorized person with ID {Id}", request.Id);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                _logger.LogInformation("Deleting authorized person with ID {Id}", id);
                var request = new DeleteProjeYetkiliKisiCommandRequest { Id = id };
                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    _logger.LogWarning("Failed to delete authorized person with ID {Id}", id);
                    return BadRequest(new { message = $"ID {id} olan proje yetkili kişisi silinemedi. Var olduğunu doğrulayın.", isSuccess = false });
                }

                return Ok(new { isSuccess = true, message = "Proje yetkili kişisi başarıyla silindi." });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error deleting authorized person with ID {Id}", id);
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        [HttpGet("roles")]
        public IActionResult GetRoles()
        {
            try
            {
                var roles = Enum.GetValues(typeof(EnumProjeRolu))
                    .Cast<EnumProjeRolu>()
                    .Select(role => new
                    {
                        id = (byte)role,
                        name = GetRoleDisplayName(role)
                    })
                    .ToList();

                return Ok(roles);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error getting project role options");
                return StatusCode(500, new { errorMessage = ex.Message, statusCode = 500, isSuccess = false });
            }
        }

        // Helper method to get display name for project role
        private string GetRoleDisplayName(EnumProjeRolu role)
        {
            return role switch
            {
                EnumProjeRolu.ProjeMuduru => "Proje Müdürü",
                EnumProjeRolu.TeknikOfisPersoneli => "Teknik Ofis Personeli",
                EnumProjeRolu.SahaMuhendisi => "Saha Mühendisi",
                EnumProjeRolu.TeknikIslerMuduru => "Teknik İşler Müdürü",
                EnumProjeRolu.IdariIslerYetkilisi => "İdari İşler Yetkilisi",
                _ => role.ToString()
            };
        }
    }
}