using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeFilter
{
    public class GetSantiyeFilterQueryHandler : IRequestHandler<GetSantiyeFilterQueryRequest, PagedResponse<GetSantiyeFilterQueryResponse>>
    {
        private readonly ISantiyeService _santiyeService;
        private readonly IMapper _mapper;
        public GetSantiyeFilterQueryHandler(ISantiyeService santiyeService, IMapper mapper)
        {
            _santiyeService = santiyeService;
            _mapper = mapper;
        }

        public async Task<PagedResponse<GetSantiyeFilterQueryResponse>> Handle(GetSantiyeFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var result = await _santiyeService.GetFilterAsync(request.Page, request.Size, "", cancellationToken);
            var mapData = _mapper.Map<List<GetSantiyeFilterQueryResponse>>(result.datas);
            return new PagedSuccessResponse<GetSantiyeFilterQueryResponse>().Success(mapData, request.Page, request.Size, result.totalCount);
        }
    }
}
