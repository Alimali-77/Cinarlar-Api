using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ils.Queries.GetIlsDropdown
{
    public class GetIlsDropdownQueryHandler : IRequestHandler<GetIlsDropdownQueryRequest, List<GetIlsDropdownQueryResponse>>
    {
        private readonly IIlService _ilService;
        private readonly IMapper _mapper;

        public GetIlsDropdownQueryHandler(IIlService ilService, IMapper mapper)
        {
            _ilService = ilService;
            _mapper = mapper;
        }

        public async Task<List<GetIlsDropdownQueryResponse>> Handle(GetIlsDropdownQueryRequest request, CancellationToken cancellationToken)
        {
            var ils = await _ilService.GetIlsDropdownAsync(cancellationToken);
            return _mapper.Map<List<GetIlsDropdownQueryResponse>>(ils);
        }
    }
}