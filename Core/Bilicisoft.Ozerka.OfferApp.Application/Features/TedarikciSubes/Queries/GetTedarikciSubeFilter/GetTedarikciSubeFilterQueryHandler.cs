using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciSubes.Queries.GetTedarikciSubeFilter
{
    public class GetTedarikciSubeFilterQueryHandler : IRequestHandler<GetTedarikciSubeFilterQueryRequest, PagedResponse<GetTedarikciSubeFilterQueryResponse>>
    {
        private readonly ITedarikciSubeService _tedarikciSubeService;
        private readonly IMapper _mapper;
        public GetTedarikciSubeFilterQueryHandler(ITedarikciSubeService tedarikciSubeService, IMapper mapper)
        {
            _mapper = mapper;
            _tedarikciSubeService = tedarikciSubeService;
        }

        public async Task<PagedResponse<GetTedarikciSubeFilterQueryResponse>> Handle(GetTedarikciSubeFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _tedarikciSubeService.GetFilterAsync(request.Page, request.Size, request.TedarikciId, "", cancellationToken);
            var mapData = _mapper.Map<List<GetTedarikciSubeFilterQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetTedarikciSubeFilterQueryResponse>().Success(mapData, request.Page, request.Size, data.totalCount);
        }
    }
}
