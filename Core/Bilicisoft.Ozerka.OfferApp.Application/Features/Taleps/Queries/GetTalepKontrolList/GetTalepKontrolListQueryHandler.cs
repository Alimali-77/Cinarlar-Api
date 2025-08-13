using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepsByTalepId;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepKontrolList
{
    public class GetTalepKontrolListQueryHandler : IRequestHandler<GetTalepKontrolListQueryRequest, PagedResponse<GetTalepKontrolListQueryResponse>>
    {
        private readonly ITalepService _talepService;
        private readonly IMapper _mapper;
        public GetTalepKontrolListQueryHandler(
            ITalepService talepService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepService = talepService;
        }

        public async Task<PagedResponse<GetTalepKontrolListQueryResponse>> Handle(GetTalepKontrolListQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepService.GetTalepKontrolListAsync(request.Page, request.Size, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTalepKontrolListQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetTalepKontrolListQueryResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
