using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Queries.GetTalepTeklifByTedarikci
{
    public class GetTalepTeklifByTedarikciQueryHandler : IRequestHandler<GetTalepTeklifByTedarikciQueryRequest, ListResponse<GetTalepTeklifByTedarikciQueryResponse>>
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly IMapper _mapper;
        public GetTalepTeklifByTedarikciQueryHandler(
            ITalepTeklifService talepTeklifService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepTeklifService = talepTeklifService;
        }

        public async Task<ListResponse<GetTalepTeklifByTedarikciQueryResponse>> Handle(GetTalepTeklifByTedarikciQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _talepTeklifService.GetTalepTeklifsByTedarikciIdAsync(request.TedarikciId, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTalepTeklifByTedarikciQueryResponse>>(datas);
            return new ListSuccessResponse<GetTalepTeklifByTedarikciQueryResponse>().Success(mapDatas);
        }
    }
}
