using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetSelectTalepTeklif
{
    public class GetSelectTalepTeklifQueryHandler : IRequestHandler<GetSelectTalepTeklifQueryRequest, SingleResponse<GetSelectTalepTeklifQueryResponse>>
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly IMapper _mapper;
        public GetSelectTalepTeklifQueryHandler(
            ITalepTeklifService talepTeklifService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepTeklifService = talepTeklifService;
        }

        public async Task<SingleResponse<GetSelectTalepTeklifQueryResponse>> Handle(GetSelectTalepTeklifQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepTeklifService.GetSelectTeklifsTedarikcisByTalepIdAsync(request.TalepId, cancellationToken);
            var mapData = _mapper.Map<GetSelectTalepTeklifQueryResponse>(data);
            return new SingleSuccessResponse<GetSelectTalepTeklifQueryResponse>().Success(mapData);
        }
    }
}
