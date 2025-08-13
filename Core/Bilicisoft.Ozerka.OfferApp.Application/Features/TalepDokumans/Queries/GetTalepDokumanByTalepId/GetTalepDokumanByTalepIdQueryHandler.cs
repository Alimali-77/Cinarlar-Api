using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDokumans.Queries.GetTalepDokumanByTalepId
{
    public class GetTalepDokumanByTalepIdQueryHandler : IRequestHandler<GetTalepDokumanByTalepIdQueryRequest, ListResponse<GetTalepDokumanByTalepIdQueryResponse>>
    {
        private readonly ITalepDokumanService _talepDokumanService;
        private readonly IMapper _mapper;
        public GetTalepDokumanByTalepIdQueryHandler(
            ITalepDokumanService talepDokumanService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepDokumanService = talepDokumanService;
        }

        public async Task<ListResponse<GetTalepDokumanByTalepIdQueryResponse>> Handle(GetTalepDokumanByTalepIdQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _talepDokumanService.GetTalepDokumansByTalepIdAsync(request.TalepId, request.UstTalepId, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTalepDokumanByTalepIdQueryResponse>>(datas);
            return new ListSuccessResponse<GetTalepDokumanByTalepIdQueryResponse>().Success(mapDatas);
        }
    }
}
