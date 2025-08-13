using Bilicisoft.Ozerka.OfferApp.Application.Features.Auth.Commands;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Auth.Commands.LoginRefreshTokenUser;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using Microsoft.AspNetCore.Mvc;

namespace Bilicisoft.Ozerka.OfferApp.WebAPI.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly IMediator _mediator;
        public AuthController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Login([FromBody] LoginUserCommandRequest loginUserCommandRequest)
        {
            SingleResponse<LoginUserCommandResponse> response = await _mediator.Send(loginUserCommandRequest);
            return Ok(response);
        }

        [HttpPost("[action]")]
        public async Task<IActionResult> RefreshTokenLogin([FromBody] LoginRefreshTokenUserCommandRequest loginRefreshTokenUserCommandRequest)
        {
            SingleResponse<LoginRefreshTokenUserCommandResponse> response = await _mediator.Send(loginRefreshTokenUserCommandRequest);
            return Ok(response);
        }
    }
}