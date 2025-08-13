using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepsByTalepId
{
    public class GetTalepsByTalepIdQueryHandler : IRequestHandler<GetTalepsByTalepIdQueryRequest, PagedResponse<GetTalepsByTalepIdQueryResponse>>
    {
        private readonly ITalepService _talepService;
        private readonly IMapper _mapper;
        public GetTalepsByTalepIdQueryHandler(
            ITalepService talepService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepService = talepService;
        }

        public async Task<PagedResponse<GetTalepsByTalepIdQueryResponse>> Handle(GetTalepsByTalepIdQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepService.GetTalepsByTalepIdAsync(request.Page, request.Size, request.TalepId, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTalepsByTalepIdQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetTalepsByTalepIdQueryResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
