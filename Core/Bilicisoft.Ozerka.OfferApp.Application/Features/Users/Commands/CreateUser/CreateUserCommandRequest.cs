using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Commands.CreateUser
{
    public class CreateUserCommandRequest : UserCreateModel, IRequest<SingleResponse<CreateUserCommandResponse>>
    {

    }
}
