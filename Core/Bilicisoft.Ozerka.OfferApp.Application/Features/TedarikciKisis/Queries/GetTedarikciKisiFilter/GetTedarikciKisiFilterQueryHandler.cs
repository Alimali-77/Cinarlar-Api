using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKisis.Queries.GetTedarikciKisiFilter
{
    public class GetTedarikciKisiFilterQueryHandler : IRequestHandler<GetTedarikciKisiFilterQueryRequest, PagedResponse<GetTedarikciKisiFilterQueryResponse>>
    {
        private readonly ITedarikciKisiService _tedarikciKisiService;
        private readonly IMapper _mapper;
        public GetTedarikciKisiFilterQueryHandler(ITedarikciKisiService tedarikciKisiService, IMapper mapper)
        {
            _mapper = mapper;
            _tedarikciKisiService = tedarikciKisiService;
        }

        public async Task<PagedResponse<GetTedarikciKisiFilterQueryResponse>> Handle(GetTedarikciKisiFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _tedarikciKisiService.GetFilterAsync(request.Page, request.Size, request.TedarikciId, "", cancellationToken);
            var mapData = _mapper.Map<List<GetTedarikciKisiFilterQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetTedarikciKisiFilterQueryResponse>().Success(mapData, request.Page, request.Size, data.totalCount);
        }
    }
}
