using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Claims.Queries.GetClaims
{
    public class GetClaimsQueryHandler : IRequestHandler<GetClaimsQueryRequest, ListResponse<GetClaimsQueryResponse>>
    {
        private readonly IClaimService _claimService;
        private readonly IMapper _mapper;
        public GetClaimsQueryHandler(IClaimService claimService, IMapper mapper)
        {
            _claimService = claimService;
            _mapper = mapper;
        }

        public async Task<ListResponse<GetClaimsQueryResponse>> Handle(GetClaimsQueryRequest request, CancellationToken cancellationToken)
        {
            List<Claim> claims = await _claimService.GetClaims(cancellationToken);
            List<GetClaimsQueryResponse> response = _mapper.Map<List<GetClaimsQueryResponse>>(claims);
            return new ListSuccessResponse<GetClaimsQueryResponse>().Success(response);
        }
    }
}
