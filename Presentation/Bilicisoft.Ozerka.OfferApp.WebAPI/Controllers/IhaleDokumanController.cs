using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IhaleDokumans.Commands.UploadIhaleDokuman;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IhaleDokumans.Commands.DeleteIhaleDokuman;
using Bilicisoft.Ozerka.OfferApp.Application.Features.IhaleDokumans.Queries.GetIhaleDokumansByIhaleId;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Http;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using System;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IhaleDokumanController : ControllerBase
    {
        private readonly IMediator _mediator;

        public IhaleDokumanController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet("byIhale/{ihaleId}")]
        public async Task<IActionResult> GetByIhaleId(long ihaleId)
        {
            try
            {
                if (ihaleId <= 0)
                {
                    return BadRequest(new
                    {
                        errorMessage = "Invalid ihale id",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                var request = new GetIhaleDokumansByIhaleIdQueryRequest { IhaleId = ihaleId };
                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    errorMessage = "An error occurred while retrieving ihale documents",
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }

        [HttpPost("upload")]
        public async Task<IActionResult> Upload([FromForm] IFormFile file, [FromForm] long ihaleId, [FromForm] EnumIhaleDokumanTuru dokumanTuru)
        {
            try
            {
                if (ihaleId <= 0)
                {
                    return BadRequest(new
                    {
                        errorMessage = "Invalid ihale id",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                if (file == null || file.Length == 0)
                {
                    return BadRequest(new
                    {
                        errorMessage = "No file was uploaded",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                var request = new UploadIhaleDokumanCommandRequest
                {
                    IhaleId = ihaleId,
                    File = file,
                    DokumanTuru = dokumanTuru
                };

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    errorMessage = "An error occurred while uploading document",
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        errorMessage = "Invalid document id",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                var request = new DeleteIhaleDokumanCommandRequest { Id = id };
                var response = await _mediator.Send(request);

                if (!response.IsSuccess)
                {
                    return NotFound(new
                    {
                        errorMessage = $"Document with ID {id} not found",
                        statusCode = 404,
                        isSuccess = false
                    });
                }

                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    errorMessage = "An error occurred while deleting document",
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }
    }
}