using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetDepoByStoks
{
    public class GetDepoByStoksQueryHandler : IRequestHandler<GetDepoByStoksQueryRequest, PagedResponse<GetDepoByStoksQueryResponse>>
    {
        private readonly IStokService _stokService;
        private readonly IMapper _mapper;
        public GetDepoByStoksQueryHandler(IStokService stokService, IMapper mapper)
        {
            _mapper = mapper;
            _stokService = stokService;
        }

        public async Task<PagedResponse<GetDepoByStoksQueryResponse>> Handle(GetDepoByStoksQueryRequest request, CancellationToken cancellationToken)
        {
            var result = await _stokService.GetFilterByDepoIdAsync(request.Page, request.Size, request.DepoId, cancellationToken);
            var mapData = _mapper.Map<List<GetDepoByStoksQueryResponse>>(result.datas);
            return new PagedSuccessResponse<GetDepoByStoksQueryResponse>().Success(mapData, request.Page, request.Size, result.totalCount);
        }
    }
}
