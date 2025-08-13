using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoFilter
{
    public class GetDepoFilterQueryHandler : IRequestHandler<GetDepoFilterQueryRequest, PagedResponse<GetDepoFilterQueryResponse>>
    {
        private readonly IDepoService _depoService;
        private readonly IMapper _mapper;
        public GetDepoFilterQueryHandler(IDepoService depoService, IMapper mapper)
        {
            _mapper = mapper;
            _depoService = depoService;
        }
        public async Task<PagedResponse<GetDepoFilterQueryResponse>> Handle(GetDepoFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var result = await _depoService.GetFilterAsync(request.Page, request.Size, request.Query, cancellationToken);
            var mapDatas = _mapper.Map<List<GetDepoFilterQueryResponse>>(result.datas);
            return new PagedSuccessResponse<GetDepoFilterQueryResponse>().Success(mapDatas, request.Page, request.Size, result.totalCount);
        }
    }
}
