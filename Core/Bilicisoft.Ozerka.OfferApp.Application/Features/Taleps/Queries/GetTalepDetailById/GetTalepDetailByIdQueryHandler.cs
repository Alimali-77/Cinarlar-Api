using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Queries.GetTalepDetailById
{
    public class GetTalepDetailByIdQueryHandler : IRequestHandler<GetTalepDetailByIdQueryRequest, SingleResponse<GetTalepDetailByIdQueryResponse>>
    {
        private readonly ITalepService _talepService;
        private readonly IMapper _mapper;
        public GetTalepDetailByIdQueryHandler(ITalepService talepService, IMapper mapper)
        {
            _mapper = mapper;
            _talepService = talepService;
        }

        public async Task<SingleResponse<GetTalepDetailByIdQueryResponse>> Handle(GetTalepDetailByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepService.GetFilterByIdAsync(request.Id, cancellationToken);
            var mapData = _mapper.Map<GetTalepDetailByIdQueryResponse>(data);
            return new SingleSuccessResponse<GetTalepDetailByIdQueryResponse>().Success(mapData);
        }
    }
}
