using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Queries.GetTedarikciDokumanFilters
{
    public class GetTedarikciDokumanFiltersQueryHandler : IRequestHandler<GetTedarikciDokumanFiltersQueryRequest, PagedResponse<GetTedarikciDokumanFiltersQueryResponse>>
    {
        private readonly ITedarikciDokumanService _tedarikciDokumanService;
        private readonly IMapper _mapper;
        public GetTedarikciDokumanFiltersQueryHandler(
            ITedarikciDokumanService tedarikciDokumanService,
            IMapper mapper)
        {
            _mapper = mapper;
            _tedarikciDokumanService = tedarikciDokumanService;
        }

        public async Task<PagedResponse<GetTedarikciDokumanFiltersQueryResponse>> Handle(GetTedarikciDokumanFiltersQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _tedarikciDokumanService.GetFilterAsync(request.Page, request.Size, request.TedarikciId, request.Query, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTedarikciDokumanFiltersQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetTedarikciDokumanFiltersQueryResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
