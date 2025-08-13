using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Auth.Commands
{
    public class LoginUserCommandRequest : IRequest<SingleResponse<LoginUserCommandResponse>>
    {
        public string UserNameOrEmail { get; set; }
        public string Password { get; set; }
    }
}
