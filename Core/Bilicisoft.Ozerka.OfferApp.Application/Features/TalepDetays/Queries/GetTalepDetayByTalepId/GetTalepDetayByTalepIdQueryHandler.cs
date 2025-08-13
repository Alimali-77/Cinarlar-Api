using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepDetays.Queries.GetTalepDetayByTalepId
{
    public class GetTalepDetayByTalepIdQueryHandler : IRequestHandler<GetTalepDetayByTalepIdQueryRequest, ListResponse<GetTalepDetayByTalepIdQueryResponse>>
    {
        private readonly ITalepDetayService _talepDetayService;
        private readonly IMapper _mapper;
        public GetTalepDetayByTalepIdQueryHandler(
            ITalepDetayService talepDetayService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepDetayService = talepDetayService;
        }

        public async Task<ListResponse<GetTalepDetayByTalepIdQueryResponse>> Handle(GetTalepDetayByTalepIdQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _talepDetayService.GetsByTalepIdAsync(request.TalepId, request.UstTalepId, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTalepDetayByTalepIdQueryResponse>>(datas);
            return new ListSuccessResponse<GetTalepDetayByTalepIdQueryResponse>().Success(mapDatas);
        }
    }
}
