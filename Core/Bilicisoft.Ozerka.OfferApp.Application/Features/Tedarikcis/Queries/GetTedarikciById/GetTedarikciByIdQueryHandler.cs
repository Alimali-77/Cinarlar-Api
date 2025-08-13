using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciById
{
    public class GetTedarikciByIdQueryHandler : IRequestHandler<GetTedarikciByIdQueryRequest, SingleResponse<GetTedarikciByIdQueryResponse>>
    {
        private readonly ITedarikciService _tedarikciService;
        private readonly IMapper _mapper;

        public GetTedarikciByIdQueryHandler(ITedarikciService tedarikciService, IMapper mapper)
        {
            _mapper = mapper;
            _tedarikciService = tedarikciService;
        }

        public async Task<SingleResponse<GetTedarikciByIdQueryResponse>> Handle(GetTedarikciByIdQueryRequest request, CancellationToken cancellationToken)
        {
            TedarikciSingleVM data = await _tedarikciService.GetByIdAsync(request.Id, cancellationToken);
            GetTedarikciByIdQueryResponse mapData = _mapper.Map<GetTedarikciByIdQueryResponse>(data);

            return new SingleSuccessResponse<GetTedarikciByIdQueryResponse>().Success(mapData);
        }
    }
}