using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Roles;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Commands.UpdateRole
{
    public class UpdateRoleCommandHandler : IRequestHandler<UpdateRoleCommandRequest, SingleResponse<UpdateRoleCommandResponse>>
    {
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        public UpdateRoleCommandHandler(IRoleService roleService, IMapper mapper)
        {
            _roleService = roleService;
            _mapper = mapper;
        }
        public async Task<SingleResponse<UpdateRoleCommandResponse>> Handle(UpdateRoleCommandRequest request, CancellationToken cancellationToken)
        {
            RoleUpdateModel model = _mapper.Map<RoleUpdateModel>(request);
            bool result = await _roleService.UpdateAsync(model, request.Claims, cancellationToken);
            return new SingleSuccessResponse<UpdateRoleCommandResponse>().Success(new() { Result = result });
        }
    }
}
