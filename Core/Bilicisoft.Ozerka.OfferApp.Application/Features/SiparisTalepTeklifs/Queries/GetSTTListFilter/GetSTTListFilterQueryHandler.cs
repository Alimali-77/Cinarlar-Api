using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Queries.GetSTTListFilter
{
    public class GetSTTListFilterQueryHandler:IRequestHandler<GetSTTListFilterQueryRequest, PagedResponse<GetSTTListFilterQueryResponse>>
    {
        private readonly ISiparisTalepTeklifService _siparisTalepTeklifService;
        private readonly IMapper _mapper;
        public GetSTTListFilterQueryHandler(
            ISiparisTalepTeklifService siparisTalepTeklifService,
            IMapper mapper)
        {
            _mapper = mapper;
            _siparisTalepTeklifService = siparisTalepTeklifService;
        }

        public async Task<PagedResponse<GetSTTListFilterQueryResponse>> Handle(GetSTTListFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _siparisTalepTeklifService.GetSiparisKontrolListAsync(request.Page, request.Size, cancellationToken);
            var mapDatas = _mapper.Map<List<GetSTTListFilterQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetSTTListFilterQueryResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
