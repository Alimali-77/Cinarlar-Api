using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Claims;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Roles;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Commands.CreateRole
{
    public class CreateRoleCommandRequest : RoleCreateModel, IRequest<SingleResponse<CreateRoleCommandResponse>>
    {
        public List<CLaimCreateOrUpdateModel> Claims { get; set; }
    }
}
