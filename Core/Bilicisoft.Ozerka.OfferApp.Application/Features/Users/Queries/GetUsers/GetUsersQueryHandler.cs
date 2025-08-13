using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Users;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetUsers
{
    public class GetUsersQueryHandler : IRequestHandler<GetUsersQueryRequest, ListResponse<GetUsersQueryResponse>>
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        public GetUsersQueryHandler(IUserService userService, IMapper mapper)
        {
            _mapper = mapper;
            _userService = userService;
        }
        public async Task<ListResponse<GetUsersQueryResponse>> Handle(GetUsersQueryRequest request, CancellationToken cancellationToken)
        {
            List<UserListVM> datas = await _userService.Gets(request.EnumRol, cancellationToken);
            List<GetUsersQueryResponse> mapDatas = _mapper.Map<List<GetUsersQueryResponse>>(datas);
            return new ListSuccessResponse<GetUsersQueryResponse>().Success(mapDatas);
        }
    }
}
