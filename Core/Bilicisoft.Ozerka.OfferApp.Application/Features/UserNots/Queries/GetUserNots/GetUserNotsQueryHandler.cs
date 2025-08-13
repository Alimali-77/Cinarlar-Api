using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.UserNots.Queries.GetUserNots
{
    public class GetUserNotsQueryHandler:IRequestHandler<GetUserNotsQueryRequest,ListResponse<GetUserNotsQueryResponse>>
    {
        private readonly IUserNotService _userNotService;
        private readonly IMapper _mapper;
        public GetUserNotsQueryHandler(IUserNotService userNotService, IMapper mapper)
        {
            _mapper = mapper;
            _userNotService = userNotService;
        }

        public async Task<ListResponse<GetUserNotsQueryResponse>> Handle(GetUserNotsQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _userNotService.GetsAsync(request.Ay, cancellationToken);
            var mapDatas = _mapper.Map<List<GetUserNotsQueryResponse>>(datas);
            return new ListSuccessResponse<GetUserNotsQueryResponse>().Success(mapDatas);
        }
    }
}
