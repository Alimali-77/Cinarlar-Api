using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTalepTeklifResume
{
    public class GetTalepTeklifResumeQueryHandler : IRequestHandler<GetTalepTeklifResumeQueryRequest, SingleResponse<GetTalepTeklifResumeQueryResponse>>
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly IMapper _mapper;
        public GetTalepTeklifResumeQueryHandler(
            ITalepTeklifService talepTeklifService,
            IMapper mapper)
        {
            _talepTeklifService = talepTeklifService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<GetTalepTeklifResumeQueryResponse>> Handle(GetTalepTeklifResumeQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepTeklifService.GetTalepTeklifByTalepTeklifNoAsync(request.TalepTeklifNo);
            var mapData = _mapper.Map<GetTalepTeklifResumeQueryResponse>(data);
            return new SingleSuccessResponse<GetTalepTeklifResumeQueryResponse>().Success(mapData);
        }
    }
}
