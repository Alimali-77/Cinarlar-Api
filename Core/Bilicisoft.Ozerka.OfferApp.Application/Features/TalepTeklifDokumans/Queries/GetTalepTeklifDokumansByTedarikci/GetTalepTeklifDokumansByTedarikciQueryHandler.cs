using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifDokumans.Queries.GetTalepTeklifDokumansByTedarikci
{
    public class GetTalepTeklifDokumansByTedarikciQueryHandler : IRequestHandler<GetTalepTeklifDokumansByTedarikciQueryRequest, PagedResponse<GetTalepTeklifDokumansByTedarikciQueryResponse>>
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly IMapper _mapper;
        public GetTalepTeklifDokumansByTedarikciQueryHandler(
            ITalepTeklifService talepTeklifService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepTeklifService = talepTeklifService;
        }

        public async Task<PagedResponse<GetTalepTeklifDokumansByTedarikciQueryResponse>> Handle(GetTalepTeklifDokumansByTedarikciQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepTeklifService.GetTalepTeklifDokumansByTedarikciIdAsync(request.Page, request.Size, request.TedarikciId, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTalepTeklifDokumansByTedarikciQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetTalepTeklifDokumansByTedarikciQueryResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
