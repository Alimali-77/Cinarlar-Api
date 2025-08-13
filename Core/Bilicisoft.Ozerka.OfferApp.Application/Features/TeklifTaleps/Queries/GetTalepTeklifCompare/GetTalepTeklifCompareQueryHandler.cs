using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepTeklifCompare
{
    public class GetTalepTeklifCompareQueryHandler : IRequestHandler<GetTalepTeklifCompareQueryRequest, SingleResponse<GetTalepTeklifCompareQueryResponse>>
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly IMapper _mapper;
        public GetTalepTeklifCompareQueryHandler(
            ITalepTeklifService talepTeklifService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepTeklifService = talepTeklifService;
        }

        public async Task<SingleResponse<GetTalepTeklifCompareQueryResponse>> Handle(GetTalepTeklifCompareQueryRequest request, CancellationToken cancellationToken)
        {
            TalepTeklifKarsilastirmaVM data = await _talepTeklifService.GetKarsilastirmaTabloByTalepIdAsync(request.TalepId, cancellationToken);
            GetTalepTeklifCompareQueryResponse mapData = _mapper.Map<GetTalepTeklifCompareQueryResponse>(data);
            return new SingleSuccessResponse<GetTalepTeklifCompareQueryResponse>().Success(mapData);
        }
    }
}
