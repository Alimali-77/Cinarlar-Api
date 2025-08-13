using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepByTedarikci
{
    public class GetTalepByTedarikciQueryHandler : IRequestHandler<GetTalepByTedarikciQueryRequest, SingleResponse<GetTalepByTedarikciQueryResponse>>
    {
        private readonly ITalepService _talepService;
        private readonly IMapper _mapper;
        public GetTalepByTedarikciQueryHandler(
            ITalepService talepService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepService = talepService;
        }

        public async Task<SingleResponse<GetTalepByTedarikciQueryResponse>> Handle(GetTalepByTedarikciQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepService.GetTalepTeklifByTedarikciGuidAndTalepGuidAsync(request.TalepGuid, request.TedarikciGuid, cancellationToken);
            var mapData = _mapper.Map<GetTalepByTedarikciQueryResponse>(data);
            return new SingleSuccessResponse<GetTalepByTedarikciQueryResponse>().Success(mapData);
        }
    }
}
