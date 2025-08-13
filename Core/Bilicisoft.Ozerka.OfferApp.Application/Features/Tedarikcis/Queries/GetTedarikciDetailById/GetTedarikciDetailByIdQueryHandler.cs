using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciDetailById
{
    public class GetTedarikciDetailByIdQueryHandler : IRequestHandler<GetTedarikciDetailByIdQueryRequest, SingleResponse<GetTedarikciDetailByIdQueryResponse>>
    {
        private readonly ITedarikciService _tedarikciService;
        private readonly IMapper _mapper;

        public GetTedarikciDetailByIdQueryHandler(ITedarikciService tedarikciService, IMapper mapper)
        {
            _tedarikciService = tedarikciService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<GetTedarikciDetailByIdQueryResponse>> Handle(GetTedarikciDetailByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _tedarikciService.GetDetailByIdAsync(request.TedarikciId, cancellationToken);
            var mapData = _mapper.Map<GetTedarikciDetailByIdQueryResponse>(data);

            return new SingleSuccessResponse<GetTedarikciDetailByIdQueryResponse>().Success(mapData);
        }
    }
}