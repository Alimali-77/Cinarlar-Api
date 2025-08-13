using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Roles;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Queries.GetRoleById
{
    public class GetRoleByIdQueryHandler:IRequestHandler<GetRoleByIdQueryRequest,SingleResponse<GetRoleByIdQueryResponse>>
    {
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        public GetRoleByIdQueryHandler(
            IRoleService roleService,
            IMapper mapper)
        {
            _mapper = mapper;
            _roleService = roleService;
        }

        public async Task<SingleResponse<GetRoleByIdQueryResponse>> Handle(GetRoleByIdQueryRequest request, CancellationToken cancellationToken)
        {
            RoleSingleVM data = await _roleService.GetByIdAsync(request.Id);
            var mapData = _mapper.Map<GetRoleByIdQueryResponse>(data);
            return new SingleSuccessResponse<GetRoleByIdQueryResponse>().Success(mapData);
        }
    }
}
