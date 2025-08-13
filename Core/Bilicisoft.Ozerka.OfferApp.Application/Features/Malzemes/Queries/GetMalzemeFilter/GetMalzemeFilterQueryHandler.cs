using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilter
{
    public class GetMalzemeFilterQueryHandler : IRequestHandler<GetMalzemeFilterQueryRequest, PagedResponse<GetMalzemeFilterQueryResponse>>
    {
        private readonly IMalzemeService _malzemeService;
        private readonly IMapper _mapper;
        public GetMalzemeFilterQueryHandler(IMalzemeService malzemeService, IMapper mapper)
        {
            _malzemeService = malzemeService;
            _mapper = mapper;
        }

        public async Task<PagedResponse<GetMalzemeFilterQueryResponse>> Handle(GetMalzemeFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var result = await _malzemeService.GetFilterAsync(
                request.Page,
                request.Size,
                request.Query,
                request.IsFavori,
                request.IsHizmet,
                request.SirketId,
                request.HasSirket,
                cancellationToken);

            List<GetMalzemeFilterQueryResponse> mapDatas = _mapper.Map<List<GetMalzemeFilterQueryResponse>>(result.datas);
            return new PagedSuccessResponse<GetMalzemeFilterQueryResponse>().Success(mapDatas, request.Page, request.Size, result.totalCount);
        }
    }
}