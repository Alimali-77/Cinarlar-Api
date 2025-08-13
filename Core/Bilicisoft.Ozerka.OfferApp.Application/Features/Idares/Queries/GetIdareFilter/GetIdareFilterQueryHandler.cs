using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Queries.GetIdareFilter
{
    public class GetIdareFilterQueryHandler : IRequestHandler<GetIdareFilterQueryRequest, PagedResponse<GetIdareFilterQueryResponse>>
    {
        private readonly IIdareService _idareService;
        private readonly IMapper _mapper;
        public GetIdareFilterQueryHandler(IIdareService idareService, IMapper mapper)
        {
            _idareService = idareService;
            _mapper = mapper;
        }

        public async Task<PagedResponse<GetIdareFilterQueryResponse>> Handle(GetIdareFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _idareService.GetFilterAsync(request.Page, request.Size, "", cancellationToken);
            var mapData = _mapper.Map<List<GetIdareFilterQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetIdareFilterQueryResponse>().Success(mapData, request.Page, request.Size, data.totalCount);
        }
    }
}
