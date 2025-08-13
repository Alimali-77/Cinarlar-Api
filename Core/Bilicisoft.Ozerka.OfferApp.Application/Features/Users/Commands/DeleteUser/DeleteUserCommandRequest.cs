using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Commands.DeleteUser
{
    public class DeleteUserCommandRequest : IRequest<SingleResponse<DeleteUserCommandResponse>>
    {
        public long Id { get; set; }
    }
}
