using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetUserFilter
{
    public class GetUserFilterQueryHandler : IRequestHandler<GetUserFilterQueryRequest, PagedResponse<GetUserFilterQueryResponse>>
    {
        private readonly IUserService _userService;
        private readonly IMapper _mapper;
        public GetUserFilterQueryHandler(
            IUserService userService,
            IMapper mapper)
        {
            _userService = userService;
            _mapper = mapper;
        }

        public async Task<PagedResponse<GetUserFilterQueryResponse>> Handle(GetUserFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _userService.GetUsersByTalepAsync(request.Page, request.Size, request.IsSatis, cancellationToken);
            var mapDatas = _mapper.Map<List<GetUserFilterQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetUserFilterQueryResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
