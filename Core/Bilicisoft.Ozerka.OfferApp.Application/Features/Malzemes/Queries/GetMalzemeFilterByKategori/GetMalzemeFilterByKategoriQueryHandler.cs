using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Malzemes.Queries.GetMalzemeFilterByKategori
{
    public class GetMalzemeFilterByKategoriQueryHandler : IRequestHandler<GetMalzemeFilterByKategoriQueryRequest, PagedResponse<GetMalzemeFilterByKategoriQueryResponse>>
    {
        private readonly IMalzemeService _malzemeService;
        private readonly IMapper _mapper;
        public GetMalzemeFilterByKategoriQueryHandler(IMalzemeService malzemeService, IMapper mapper)
        {
            _malzemeService = malzemeService;
            _mapper = mapper;
        }

        public async Task<PagedResponse<GetMalzemeFilterByKategoriQueryResponse>> Handle(GetMalzemeFilterByKategoriQueryRequest request, CancellationToken cancellationToken)
        {
            var result = await _malzemeService.GetFilterByKategoriAsync(
                request.Page,
                request.Size,
                request.KategoriId,
                request.SirketId,
                request.HasSirket,
                cancellationToken);

            List<GetMalzemeFilterByKategoriQueryResponse> mapDatas = _mapper.Map<List<GetMalzemeFilterByKategoriQueryResponse>>(result.datas);
            return new PagedSuccessResponse<GetMalzemeFilterByKategoriQueryResponse>().Success(mapDatas, request.Page, request.Size, result.totalCount);
        }
    }
}