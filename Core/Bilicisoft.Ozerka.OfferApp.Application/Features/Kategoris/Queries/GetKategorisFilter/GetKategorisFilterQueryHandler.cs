using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategorisFilter
{
    public class GetKategorisFilterQueryHandler : IRequestHandler<GetKategorisFilterQueryRequest, PagedResponse<GetKategorisFilterQueryResponse>>
    {
        private readonly IKategoriService _kategoriService;
        private readonly IMapper _mapper;
        public GetKategorisFilterQueryHandler(IKategoriService kategoriService, IMapper mapper)
        {
            _mapper = mapper;
            _kategoriService = kategoriService;
        }

        public async Task<PagedResponse<GetKategorisFilterQueryResponse>> Handle(GetKategorisFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _kategoriService.GetsAsync(request.Page, request.Size, cancellationToken);
            var mapDatas = _mapper.Map<List<GetKategorisFilterQueryResponse>>(data.kategoris);
            return new PagedSuccessResponse<GetKategorisFilterQueryResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
