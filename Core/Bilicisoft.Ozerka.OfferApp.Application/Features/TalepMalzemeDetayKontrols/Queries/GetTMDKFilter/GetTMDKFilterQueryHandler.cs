using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayKontrols.Queries.GetTMDKFilter
{
    public class GetTMDKFilterQueryHandler:IRequestHandler<GetTMDKFilterQueryRequest, PagedResponse<GetTMDKFilterQueryResponse>>
    {
        private readonly ITalepMalzemeDetayKontrolService _talepMalzemeDetayKontrolService;
        private readonly IMapper _mapper;
        public GetTMDKFilterQueryHandler(
            ITalepMalzemeDetayKontrolService talepMalzemeDetayKontrolService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepMalzemeDetayKontrolService = talepMalzemeDetayKontrolService;
        }

        public async Task<PagedResponse<GetTMDKFilterQueryResponse>> Handle(GetTMDKFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _talepMalzemeDetayKontrolService.GetsAsync(request.SiparisId, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTMDKFilterQueryResponse>>(datas);
            return new PagedSuccessResponse<GetTMDKFilterQueryResponse>().Success(mapDatas, 0, mapDatas.Count, mapDatas.Count);
        }
    }
}
