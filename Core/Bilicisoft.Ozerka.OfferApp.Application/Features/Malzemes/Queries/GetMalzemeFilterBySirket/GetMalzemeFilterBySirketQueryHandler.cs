using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilterBySirket
{
    public class GetMalzemeFilterBySirketQueryHandler : IRequestHandler<GetMalzemeFilterBySirketQueryRequest, PagedResponse<GetMalzemeFilterBySirketQueryResponse>>
    {
        private readonly IMalzemeService _malzemeService;
        private readonly IMapper _mapper;

        public GetMalzemeFilterBySirketQueryHandler(IMalzemeService malzemeService, IMapper mapper)
        {
            _malzemeService = malzemeService;
            _mapper = mapper;
        }

        public async Task<PagedResponse<GetMalzemeFilterBySirketQueryResponse>> Handle(GetMalzemeFilterBySirketQueryRequest request, CancellationToken cancellationToken)
        {
            var result = await _malzemeService.GetFilterBySirketAsync(
                request.Page,
                request.Size,
                request.SirketId,
                cancellationToken);

            List<GetMalzemeFilterBySirketQueryResponse> mapDatas = _mapper.Map<List<GetMalzemeFilterBySirketQueryResponse>>(result.datas);
            return new PagedSuccessResponse<GetMalzemeFilterBySirketQueryResponse>().Success(mapDatas, request.Page, request.Size, result.totalCount);
        }
    }
}