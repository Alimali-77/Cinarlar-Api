using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Queries.GetIlcesBySehirId
{
    public class GetIlcesBySehirIdQueryHandler : IRequestHandler<GetIlcesBySehirIdQueryRequest, List<GetIlcesBySehirIdQueryResponse>>
    {
        private readonly IIlceService _ilceService;
        private readonly IMapper _mapper;

        public GetIlcesBySehirIdQueryHandler(IIlceService ilceService, IMapper mapper)
        {
            _ilceService = ilceService;
            _mapper = mapper;
        }

        public async Task<List<GetIlcesBySehirIdQueryResponse>> Handle(GetIlcesBySehirIdQueryRequest request, CancellationToken cancellationToken)
        {
            var ilces = await _ilceService.GetIlcesBySehirIdAsync(request.SehirId, cancellationToken);
            return _mapper.Map<List<GetIlcesBySehirIdQueryResponse>>(ilces);
        }
    }
}