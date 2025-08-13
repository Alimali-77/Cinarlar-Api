using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepFilter
{
    public class GetTalepFilterQueryHandler : IRequestHandler<GetTalepFilterQueryRequest, PagedResponse<GetTalepFilterQueryResponse>>
    {
        private readonly ITalepService _talepService;
        private readonly IMapper _mapper;
        public GetTalepFilterQueryHandler(ITalepService talepService, IMapper mapper)
        {
            _talepService = talepService;
            _mapper = mapper;
        }
        public async Task<PagedResponse<GetTalepFilterQueryResponse>> Handle(GetTalepFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepService.GetFilterAsync(request.Page, request.Size, "", request.IsTeklif, request.Model, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTalepFilterQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetTalepFilterQueryResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
