using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Queries.GetTalepTeklifDokumansByTalepTeklifId
{
    public class GetTalepTeklifDokumansByTalepTeklifIdQueryHandler : IRequestHandler<GetTalepTeklifDokumansByTalepTeklifIdQueryRequest, PagedResponse<GetTalepTeklifDokumansByTalepTeklifIdQueryResponse>>
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly IMapper _mapper;
        public GetTalepTeklifDokumansByTalepTeklifIdQueryHandler(
            ITalepTeklifService talepTeklifService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepTeklifService = talepTeklifService;
        }

        public async Task<PagedResponse<GetTalepTeklifDokumansByTalepTeklifIdQueryResponse>> Handle(GetTalepTeklifDokumansByTalepTeklifIdQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _talepTeklifService.GetTalepTeklifDokumansByTalepTeklifIdAsync(request.TalepTeklifId, request.SiparisId, request.IsFatura, cancellationToken);
            var mapData = _mapper.Map<List<GetTalepTeklifDokumansByTalepTeklifIdQueryResponse>>(datas);
            return new PagedSuccessResponse<GetTalepTeklifDokumansByTalepTeklifIdQueryResponse>().Success(mapData, 0, datas.Count, datas.Count);
        }
    }
}
