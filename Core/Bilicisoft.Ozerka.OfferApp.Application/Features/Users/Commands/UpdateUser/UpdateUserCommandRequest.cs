using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Commands.UpdateUser
{
    public class UpdateUserCommandRequest : UserUpdateModel, IRequest<SingleResponse<UpdateUserCommandResponse>>
    {
    }
}
