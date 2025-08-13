using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Taleps;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepById
{
    public class GetTalepByIdQueryHandler : IRequestHandler<GetTalepByIdQueryRequest, SingleResponse<GetTalepByIdQueryResponse>>
    {
        private readonly ITalepService _talepService;
        private readonly IMapper _mapper;
        public GetTalepByIdQueryHandler(ITalepService talepService, IMapper mapper)
        {
            _talepService = talepService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<GetTalepByIdQueryResponse>> Handle(GetTalepByIdQueryRequest request, CancellationToken cancellationToken)
        {
            TalepSingleVM data = await _talepService.GetByIdAsync(request.Id, cancellationToken);
            var mapData = _mapper.Map<GetTalepByIdQueryResponse>(data);
            return new SingleSuccessResponse<GetTalepByIdQueryResponse>().Success(mapData);
        }
    }
}
