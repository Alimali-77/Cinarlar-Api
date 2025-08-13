using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetStokByMalzemeAndDepo
{
    public class GetStokByMalzemeAndDepoQueryHandler : IRequestHandler<GetStokByMalzemeAndDepoQueryRequest, ListResponse<GetStokByMalzemeAndDepoQueryResponse>>
    {
        private readonly IStokService _stokService;
        private readonly IMapper _mapper;
        public GetStokByMalzemeAndDepoQueryHandler(
            IStokService stokService,
            IMapper mapper)
        {
            _stokService = stokService;
            _mapper = mapper;
        }

        public async Task<ListResponse<GetStokByMalzemeAndDepoQueryResponse>> Handle(GetStokByMalzemeAndDepoQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _stokService.GetStokDetayByDepoIdAndMalzemeIdAsync(request.MalzemeId, request.DepoId, cancellationToken);
            var mapDatas = _mapper.Map<List<GetStokByMalzemeAndDepoQueryResponse>>(datas);
            return new ListSuccessResponse<GetStokByMalzemeAndDepoQueryResponse>().Success(mapDatas);
        }
    }
}
