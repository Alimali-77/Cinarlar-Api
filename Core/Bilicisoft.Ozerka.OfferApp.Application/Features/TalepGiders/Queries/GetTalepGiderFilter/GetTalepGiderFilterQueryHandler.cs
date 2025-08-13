using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepGiders.Queries.GetTalepGiderFilter
{
    public class GetTalepGiderFilterQueryHandler : IRequestHandler<GetTalepGiderFilterQueryRequest, PagedResponse<GetTalepGiderFilterQueryResponse>>
    {
        private readonly ITalepGiderService _talepGiderService;
        private readonly IMapper _mapper;
        public GetTalepGiderFilterQueryHandler(
            ITalepGiderService talepGiderService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepGiderService = talepGiderService;
        }

        public async Task<PagedResponse<GetTalepGiderFilterQueryResponse>> Handle(GetTalepGiderFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepGiderService.GetFilterByTalepIdAsync(request.Page, request.Size, request.TalepId, cancellationToken);
            List<GetTalepGiderFilterQueryResponse> mapDatas = _mapper.Map<List<GetTalepGiderFilterQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetTalepGiderFilterQueryResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
