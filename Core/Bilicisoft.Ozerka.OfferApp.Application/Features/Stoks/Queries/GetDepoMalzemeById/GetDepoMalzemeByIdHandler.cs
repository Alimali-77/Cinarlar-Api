using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetDepoMalzemeById
{
    public class GetDepoMalzemeByIdHandler : IRequestHandler<GetDepoMalzemeByIdRequest, ListResponse<GetDepoMalzemeByIdResponse>>
    {
        private readonly IStokService _stokService;
        private readonly IMapper _mapper;
        public GetDepoMalzemeByIdHandler(IStokService stokService, IMapper mapper)
        {
            _mapper = mapper;
            _stokService = stokService;
        }
        public async Task<ListResponse<GetDepoMalzemeByIdResponse>> Handle(GetDepoMalzemeByIdRequest request, CancellationToken cancellationToken)
        {
            var datas = await _stokService.GetStokByDepoIdAndMalzemeIdAsync(request.MalzemeId, request.DepoId, cancellationToken);
            var mapDatas = _mapper.Map<List<GetDepoMalzemeByIdResponse>>(datas);
            return new ListSuccessResponse<GetDepoMalzemeByIdResponse>().Success(mapDatas);
        }
    }
}
