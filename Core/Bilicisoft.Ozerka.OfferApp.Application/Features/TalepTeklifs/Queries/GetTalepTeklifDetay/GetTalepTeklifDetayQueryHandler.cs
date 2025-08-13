using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepTeklifs.Queries.GetTalepTeklifDetay
{
    public class GetTalepTeklifDetayQueryHandler : IRequestHandler<GetTalepTeklifDetayQueryRequest, SingleResponse<GetTalepTeklifDetayQueryResponse>>
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly IMapper _mapper;
        public GetTalepTeklifDetayQueryHandler(
            ITalepTeklifService talepTeklifService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepTeklifService = talepTeklifService;
        }

        public async Task<SingleResponse<GetTalepTeklifDetayQueryResponse>> Handle(GetTalepTeklifDetayQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepTeklifService.GetTalepTeklifDetayByIdAsync(request.Id, cancellationToken);
            var mapData = _mapper.Map<GetTalepTeklifDetayQueryResponse>(data);
            return new SingleSuccessResponse<GetTalepTeklifDetayQueryResponse>().Success(mapData);
        }
    }
}
