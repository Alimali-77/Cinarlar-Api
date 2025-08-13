using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Claims;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Roles;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Commands.UpdateRole
{
    public class UpdateRoleCommandRequest : RoleUpdateModel, IRequest<SingleResponse<UpdateRoleCommandResponse>>
    {
        public List<CLaimCreateOrUpdateModel> Claims { get; set; }
    }
}
