using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayYorums.Queries.GetTalepMalzemeDetayYorumsById
{
    public class GetTalepMalzemeDetayYorumsByIdQueryHandler : IRequestHandler<GetTalepMalzemeDetayYorumsByIdQueryRequest, ListResponse<GetTalepMalzemeDetayYorumsByIdQueryResponse>>
    {
        private readonly ITalepMalzemeDetayYorumService _talepMalzemeDetayYorumService;
        private readonly IMapper _mapper;
        public GetTalepMalzemeDetayYorumsByIdQueryHandler(
            ITalepMalzemeDetayYorumService talepMalzemeDetayYorumService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepMalzemeDetayYorumService = talepMalzemeDetayYorumService;
        }

        public async Task<ListResponse<GetTalepMalzemeDetayYorumsByIdQueryResponse>> Handle(GetTalepMalzemeDetayYorumsByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _talepMalzemeDetayYorumService.Gets(request.TalepId, request.TalepMalzemeId, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTalepMalzemeDetayYorumsByIdQueryResponse>>(datas);
            return new ListSuccessResponse<GetTalepMalzemeDetayYorumsByIdQueryResponse>().Success(mapDatas);
        }
    }
}
