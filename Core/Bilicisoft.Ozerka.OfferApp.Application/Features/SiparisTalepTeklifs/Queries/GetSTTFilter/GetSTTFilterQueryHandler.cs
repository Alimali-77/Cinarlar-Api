using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SiparisTalepTeklifs.Queries.GetSTTFilter
{
    public class GetSTTFilterQueryHandler : IRequestHandler<GetSTTFilterQueryRequest, PagedResponse<GetSTTFilterQueryResponse>>
    {
        private readonly ISiparisTalepTeklifService _siparisTalepTeklifService;
        private readonly IMapper _mapper;
        public GetSTTFilterQueryHandler(
            ISiparisTalepTeklifService siparisTalepTeklifService,
            IMapper mapper)
        {
            _mapper = mapper;
            _siparisTalepTeklifService = siparisTalepTeklifService;
        }

        public async Task<PagedResponse<GetSTTFilterQueryResponse>> Handle(GetSTTFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _siparisTalepTeklifService.GetIrsaliyeKontrolsAsync(request.Page, request.Size, request.IsDashboard, cancellationToken);
            var mapDatas = _mapper.Map<List<GetSTTFilterQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetSTTFilterQueryResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
