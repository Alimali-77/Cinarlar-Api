using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Dashboards.Queries.GetDashboardByTalep
{
    public class GetDashboardByTalepQueryHandler : IRequestHandler<GetDashboardByTalepQueryRequest, SingleResponse<GetDashboardByTalepQueryResponse>>
    {
        private readonly ITalepService _talepService;
        private readonly IMapper _mapper;
        public GetDashboardByTalepQueryHandler(
            ITalepService talepService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepService = talepService;
        }

        public async Task<SingleResponse<GetDashboardByTalepQueryResponse>> Handle(GetDashboardByTalepQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepService.GetDashboardAsync();
            var mapData = _mapper.Map<GetDashboardByTalepQueryResponse>(data);
            return new SingleSuccessResponse<GetDashboardByTalepQueryResponse>().Success(mapData);
        }
    }
}
