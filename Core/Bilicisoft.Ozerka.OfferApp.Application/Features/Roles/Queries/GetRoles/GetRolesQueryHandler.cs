using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Roles.Queries.GetRoles
{
    public class GetRolesQueryHandler : IRequestHandler<GetRolesQueryRequest, PagedResponse<GetRolesQueryResponse>>
    {
        private readonly IRoleService _roleService;
        private readonly IMapper _mapper;
        public GetRolesQueryHandler(
            IRoleService roleService,
            IMapper mapper)
        {
            _mapper = mapper;
            _roleService = roleService;
        }

        public async Task<PagedResponse<GetRolesQueryResponse>> Handle(GetRolesQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _roleService.GetFilterAsync(request.Page, request.Size);
            var mapData = _mapper.Map<List<GetRolesQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetRolesQueryResponse>().Success(mapData, request.Page, request.Size, data.totalCount);
        }
    }
}
