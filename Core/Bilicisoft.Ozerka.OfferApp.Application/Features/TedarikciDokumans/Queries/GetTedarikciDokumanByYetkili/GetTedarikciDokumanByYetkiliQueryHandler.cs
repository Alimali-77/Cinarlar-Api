using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciDokumans.Queries.GetTedarikciDokumanByYetkili
{
    public class GetTedarikciDokumanByYetkiliQueryHandler : IRequestHandler<GetTedarikciDokumanByYetkiliQueryRequest, ListResponse<GetTedarikciDokumanByYetkiliQueryResponse>>
    {
        private readonly ITedarikciDokumanService _tedarikciDokumanService;
        private readonly IMapper _mapper;
        public GetTedarikciDokumanByYetkiliQueryHandler(
            ITedarikciDokumanService tedarikciDokumanService,
            IMapper mapper)
        {
            _mapper = mapper;
            _tedarikciDokumanService = tedarikciDokumanService;
        }

        public async Task<ListResponse<GetTedarikciDokumanByYetkiliQueryResponse>> Handle(GetTedarikciDokumanByYetkiliQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _tedarikciDokumanService.GetTedarikciDokumanByYetkilis(request.Id);
            var mapData = _mapper.Map<List<GetTedarikciDokumanByYetkiliQueryResponse>>(datas);
            return new ListSuccessResponse<GetTedarikciDokumanByYetkiliQueryResponse>().Success(mapData);
        }
    }
}
