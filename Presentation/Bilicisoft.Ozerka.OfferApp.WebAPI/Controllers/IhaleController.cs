// src\Presentation\Bilicisoft.Ozerka.OfferApp.WebAPI\Controllers\IhaleController.cs
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Commands.CreateIhale;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Commands.UpdateIhale;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Queries.GetIhaleById;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Queries.GetIhaleFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ihales;

namespace Bilicisoft.Ozerka.OfferApp.WebApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class IhaleController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IIhaleService _ihaleService;

        public IhaleController(IMediator mediator, IIhaleService ihaleService)
        {
            _mediator = mediator;
            _ihaleService = ihaleService;
        }

        [HttpPost("filter")]
        public async Task<IActionResult> GetFilter([FromBody] GetIhaleFilterQueryRequest request)
        {
            try
            {
                if (request.Page <= 0) request.Page = 1;
                if (request.Size <= 0) request.Size = 10;

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    errorMessage = "An error occurred while retrieving ihale list",
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(long id)
        {
            try
            {
                if (id <= 0)
                {
                    return BadRequest(new
                    {
                        errorMessage = "Invalid ihale id",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                var request = new GetIhaleByIdQueryRequest { Id = id };
                var response = await _mediator.Send(request);

                if (response.Ihale == null)
                {
                    return NotFound(new
                    {
                        errorMessage = $"Ihale with ID {id} not found",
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
                    errorMessage = "An error occurred while retrieving ihale details",
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateIhaleCommandRequest request)
        {
            try
            {
                if (request == null || request.ProjeId <= 0 || string.IsNullOrWhiteSpace(request.IsinAdi))
                {
                    return BadRequest(new
                    {
                        errorMessage = "Invalid ihale data",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                // Validate YillikOdenekDilimleri
                if (!string.IsNullOrWhiteSpace(request.YillikOdenekDilimleri))
                {
                    if (!_ihaleService.ValidateYillikOdenekDilimleri(request.YillikOdenekDilimleri))
                    {
                        return BadRequest(new
                        {
                            errorMessage = "Yıllık ödenek dilimleri toplamı 100%'ü geçemez",
                            statusCode = 400,
                            isSuccess = false
                        });
                    }
                }

                // Validate percentage fields
                if (!_ihaleService.ValidatePercentageFields(request.EnumAvansDurumu, request.AvanYuzdesi))
                {
                    return BadRequest(new
                    {
                        errorMessage = "Avans yüzde değeri geçersiz",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                // Validate Is Deneyim Orani
                if (!_ihaleService.ValidateIsDeneyimOrani(request.IsDeneyimOrani))
                {
                    return BadRequest(new
                    {
                        errorMessage = "İş deneyim oranı 0-100 arasında olmalıdır",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                // Validate Doviz and Kur
                if (!_ihaleService.ValidateDovizKur(request.EnumDovizTuru, request.Kur))
                {
                    return BadRequest(new
                    {
                        errorMessage = request.EnumDovizTuru == EnumDovizTuru.TRY
                            ? "TRY için kur değeri 1.0 olmalıdır"
                            : "Döviz kuru 0'dan büyük olmalıdır",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    errorMessage = "An error occurred while creating ihale",
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }

        [HttpPut]
        public async Task<IActionResult> Update([FromBody] UpdateIhaleCommandRequest request)
        {
            try
            {
                if (request == null || request.Id <= 0 || request.ProjeId <= 0 || string.IsNullOrWhiteSpace(request.IsinAdi))
                {
                    return BadRequest(new
                    {
                        errorMessage = "Invalid ihale data",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                // Validate YillikOdenekDilimleri
                if (!string.IsNullOrWhiteSpace(request.YillikOdenekDilimleri))
                {
                    if (!_ihaleService.ValidateYillikOdenekDilimleri(request.YillikOdenekDilimleri))
                    {
                        return BadRequest(new
                        {
                            errorMessage = "Yıllık ödenek dilimleri toplamı 100%'ü geçemez",
                            statusCode = 400,
                            isSuccess = false
                        });
                    }
                }

                // Validate percentage fields
                if (!_ihaleService.ValidatePercentageFields(request.EnumAvansDurumu, request.AvanYuzdesi))
                {
                    return BadRequest(new
                    {
                        errorMessage = "Avans yüzde değeri geçersiz",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                // Validate Is Deneyim Orani
                if (!_ihaleService.ValidateIsDeneyimOrani(request.IsDeneyimOrani))
                {
                    return BadRequest(new
                    {
                        errorMessage = "İş deneyim oranı 0-100 arasında olmalıdır",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                // Validate Doviz and Kur
                if (!_ihaleService.ValidateDovizKur(request.EnumDovizTuru, request.Kur))
                {
                    return BadRequest(new
                    {
                        errorMessage = request.EnumDovizTuru == EnumDovizTuru.TRY
                            ? "TRY için kur değeri 1.0 olmalıdır"
                            : "Döviz kuru 0'dan büyük olmalıdır",
                        statusCode = 400,
                        isSuccess = false
                    });
                }

                var response = await _mediator.Send(request);
                return Ok(response);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    errorMessage = "An error occurred while updating ihale",
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }

        [HttpPost("validate-yillik-odenek")]
        public IActionResult ValidateYillikOdenek([FromBody] string yillikOdenekDilimleri)
        {
            try
            {
                bool isValid = _ihaleService.ValidateYillikOdenekDilimleri(yillikOdenekDilimleri);
                return Ok(new { isValid });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    errorMessage = "An error occurred while validating yillik odenek dilimleri",
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }

        [HttpPost("validate-percentages")]
        public IActionResult ValidatePercentages([FromBody] PercentageValidationRequest request)
        {
            try
            {
                bool isValid = _ihaleService.ValidatePercentageFields(
                    request.EnumAvansDurumu,
                    request.AvanYuzdesi);
                return Ok(new { isValid });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    errorMessage = "An error occurred while validating percentage fields",
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }

        [HttpPost("validate-is-deneyim-orani")]
        public IActionResult ValidateIsDeneyimOrani([FromBody] decimal isDeneyimOrani)
        {
            try
            {
                bool isValid = _ihaleService.ValidateIsDeneyimOrani(isDeneyimOrani);
                return Ok(new { isValid });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    errorMessage = "An error occurred while validating is deneyim orani",
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }

        [HttpPost("validate-doviz-kur")]
        public IActionResult ValidateDovizKur([FromBody] DovizKurValidationRequest request)
        {
            try
            {
                bool isValid = _ihaleService.ValidateDovizKur(request.EnumDovizTuru, request.Kur);
                return Ok(new { isValid });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    errorMessage = "An error occurred while validating doviz kur",
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }

        [HttpGet("doviz-types")]
        public IActionResult GetDovizTypes()
        {
            try
            {
                var dovizTypes = new[]
                {
                    new { Value = (int)EnumDovizTuru.TRY, Text = "TRY", DefaultKur = 1.0M },
                    new { Value = (int)EnumDovizTuru.USD, Text = "USD", DefaultKur = 0.0M },
                    new { Value = (int)EnumDovizTuru.EUR, Text = "EUR", DefaultKur = 0.0M },
                    new { Value = (int)EnumDovizTuru.GBP, Text = "GBP", DefaultKur = 0.0M }
                };

                return Ok(dovizTypes);
            }
            catch (Exception ex)
            {
                return StatusCode(500, new
                {
                    errorMessage = "An error occurred while retrieving doviz types",
                    statusCode = 500,
                    isSuccess = false
                });
            }
        }
    }

    public class PercentageValidationRequest
    {
        public EnumAvansDurumu EnumAvansDurumu { get; set; }
        public decimal? AvanYuzdesi { get; set; }
    }
}