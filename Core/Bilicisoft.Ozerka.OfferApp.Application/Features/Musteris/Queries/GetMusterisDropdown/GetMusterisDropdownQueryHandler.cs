using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Queries.GetMusterisDropdown
{
    public class GetMusterisDropdownQueryHandler : IRequestHandler<GetMusterisDropdownQueryRequest, List<GetMusterisDropdownQueryResponse>>
    {
        private readonly IMusteriService _musteriService;
        private readonly IMapper _mapper;

        public GetMusterisDropdownQueryHandler(IMusteriService musteriService, IMapper mapper)
        {
            _musteriService = musteriService;
            _mapper = mapper;
        }

        public async Task<List<GetMusterisDropdownQueryResponse>> Handle(GetMusterisDropdownQueryRequest request, CancellationToken cancellationToken)
        {
            var musteris = await _musteriService.GetMusterisDropdownAsync(cancellationToken);
            return _mapper.Map<List<GetMusterisDropdownQueryResponse>>(musteris);
        }
    }
}
