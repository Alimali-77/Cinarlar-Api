using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdaresDropdown
{
    public class GetIdaresDropdownQueryHandler : IRequestHandler<GetIdaresDropdownQueryRequest, ListResponse<GetIdaresDropdownQueryResponse>>
    {
        private readonly IIdareService _idareService;
        private readonly IMapper _mapper;
        public GetIdaresDropdownQueryHandler(IIdareService idareService, IMapper mapper)
        {
            _idareService = idareService;
            _mapper = mapper;
        }
        public async Task<ListResponse<GetIdaresDropdownQueryResponse>> Handle(GetIdaresDropdownQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _idareService.GetsIdareDropdownAsync(cancellationToken);
            var mapDatas = _mapper.Map<List<GetIdaresDropdownQueryResponse>>(datas);
            return new ListSuccessResponse<GetIdaresDropdownQueryResponse>().Success(mapDatas);
        }
    }
}
