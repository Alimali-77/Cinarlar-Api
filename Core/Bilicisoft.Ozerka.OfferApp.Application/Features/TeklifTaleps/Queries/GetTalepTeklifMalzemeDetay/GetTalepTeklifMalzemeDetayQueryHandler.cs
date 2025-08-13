using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepTeklifMalzemeDetay
{
    public class GetTalepTeklifMalzemeDetayQueryHandler : IRequestHandler<GetTalepTeklifMalzemeDetayQueryRequest, ListResponse<GetTalepTeklifMalzemeDetayQueryResponse>>
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly IMapper _mapper;
        public GetTalepTeklifMalzemeDetayQueryHandler(
            ITalepTeklifService talepTeklifService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepTeklifService = talepTeklifService;
        }

        public async Task<ListResponse<GetTalepTeklifMalzemeDetayQueryResponse>> Handle(GetTalepTeklifMalzemeDetayQueryRequest request, CancellationToken cancellationToken)
        {
            List<TalepTeklifKarsilastirmaDetayVM> datas = await _talepTeklifService.GetTalepTeklifMalzemeDetayByIdAsync(request.TalepTeklifId, request.TalepMalzemeId, cancellationToken);
            List<GetTalepTeklifMalzemeDetayQueryResponse> mapDatas = _mapper.Map<List<GetTalepTeklifMalzemeDetayQueryResponse>>(datas);
            return new ListSuccessResponse<GetTalepTeklifMalzemeDetayQueryResponse>().Success(mapDatas);
        }
    }
}
