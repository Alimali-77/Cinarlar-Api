using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdareById
{
    public class GetIdareByIdQueryHandler : IRequestHandler<GetIdareByIdQueryRequest, SingleResponse<GetIdareByIdQueryResponse>>
    {
        private readonly IIdareService _idareService;
        private readonly IMapper _mapper;
        public GetIdareByIdQueryHandler(IIdareService idareService, IMapper mapper)
        {
            _idareService = idareService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<GetIdareByIdQueryResponse>> Handle(GetIdareByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _idareService.GetByIdAsync(request.Id, cancellationToken);
            var mapData = _mapper.Map<GetIdareByIdQueryResponse>(data);
            return new SingleSuccessResponse<GetIdareByIdQueryResponse>().Success(mapData);
        }
    }
}
