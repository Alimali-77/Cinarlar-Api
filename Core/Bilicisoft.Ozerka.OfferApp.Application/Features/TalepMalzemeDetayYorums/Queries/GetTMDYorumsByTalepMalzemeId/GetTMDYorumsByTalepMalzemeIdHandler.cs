using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayYorums.Queries.GetTMDYorumsByTalepMalzemeId
{
    public class GetTMDYorumsByTalepMalzemeIdHandler : IRequestHandler<GetTMDYorumsByTalepMalzemeIdRequest, ListResponse<GetTMDYorumsByTalepMalzemeIdResponse>>
    {
        private readonly ITalepMalzemeDetayYorumService _talepMalzemeDetayYorumService;
        private readonly IMapper _mapper;
        public GetTMDYorumsByTalepMalzemeIdHandler(
            ITalepMalzemeDetayYorumService talepMalzemeDetayYorumService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepMalzemeDetayYorumService = talepMalzemeDetayYorumService;
        }

        public async Task<ListResponse<GetTMDYorumsByTalepMalzemeIdResponse>> Handle(GetTMDYorumsByTalepMalzemeIdRequest request, CancellationToken cancellationToken)
        {
            var datas = await _talepMalzemeDetayYorumService.GetTalepMalzemeDetayYorumsByTalepId(request.TalepId, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTMDYorumsByTalepMalzemeIdResponse>>(datas);
            return new ListSuccessResponse<GetTMDYorumsByTalepMalzemeIdResponse>().Success(mapDatas);
        }
    }
}
