using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Queries.GetTalepMalzemeByTalepId
{
    public class GetTalepMalzemeByTalepIdCommandHandler : IRequestHandler<GetTalepMalzemeByTalepIdCommandRequest, PagedResponse<GetTalepMalzemeByTalepIdCommandResponse>>
    {
        private readonly ITalepMalzemeService _talepMalzemeService;
        private readonly IMapper _mapper;
        public GetTalepMalzemeByTalepIdCommandHandler(
            ITalepMalzemeService talepMalzemeService,
            IMapper mapper)
        {
            _talepMalzemeService = talepMalzemeService;
            _mapper = mapper;
        }

        public async Task<PagedResponse<GetTalepMalzemeByTalepIdCommandResponse>> Handle(GetTalepMalzemeByTalepIdCommandRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepMalzemeService.GetTalepMalzemesByTalepIdAsync(request.Page, request.Size, request.TalepId, request.IsAll, request.IsTeklif, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTalepMalzemeByTalepIdCommandResponse>>(data.datas);
            return new PagedSuccessResponse<GetTalepMalzemeByTalepIdCommandResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
