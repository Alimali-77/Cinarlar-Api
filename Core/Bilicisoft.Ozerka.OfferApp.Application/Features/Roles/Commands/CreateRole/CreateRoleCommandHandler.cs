using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Roles;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Commands.CreateRole
{
    public class CreateRoleCommandHandler : IRequestHandler<CreateRoleCommandRequest, SingleResponse<CreateRoleCommandResponse>>
    {
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        public CreateRoleCommandHandler(IRoleService roleService, IMapper mapper)
        {
            _roleService = roleService;
            _mapper = mapper;
        }
        public async Task<SingleResponse<CreateRoleCommandResponse>> Handle(CreateRoleCommandRequest request, CancellationToken cancellationToken)
        {
            RoleCreateModel model = _mapper.Map<RoleCreateModel>(request);
            (bool result, long id) result = await _roleService.CreateAsync(model, request.Claims, cancellationToken);
            return new SingleSuccessResponse<CreateRoleCommandResponse>().Success(new() { Result = result.result, Id = result.id });
        }
    }
}
