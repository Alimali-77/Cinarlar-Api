using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Auth.Commands.LoginRefreshTokenUser
{
    public class LoginRefreshTokenUserCommandRequest : IRequest<SingleResponse<LoginRefreshTokenUserCommandResponse>>
    {
        public string RefreshToken { get; set; }
    }
}
