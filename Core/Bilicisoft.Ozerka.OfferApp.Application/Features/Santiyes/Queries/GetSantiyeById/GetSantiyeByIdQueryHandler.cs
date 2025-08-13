using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Santiyes;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeById
{
    public class GetSantiyeByIdQueryHandler : IRequestHandler<GetSantiyeByIdQueryRequest, SingleResponse<GetSantiyeByIdQueryResponse>>
    {
        private readonly ISantiyeService _santiyeService;
        private readonly IMapper _mapper;
        public GetSantiyeByIdQueryHandler(ISantiyeService santiyeService, IMapper mapper)
        {
            _mapper = mapper;
            _santiyeService = santiyeService;
        }

        public async Task<SingleResponse<GetSantiyeByIdQueryResponse>> Handle(GetSantiyeByIdQueryRequest request, CancellationToken cancellationToken)
        {
            SantiyeSingleVM data = await _santiyeService.GetByIdAsync(request.Id, cancellationToken);
            GetSantiyeByIdQueryResponse mapData = _mapper.Map<GetSantiyeByIdQueryResponse>(data);
            return new SingleSuccessResponse<GetSantiyeByIdQueryResponse>().Success(mapData);
        }
    }
}
