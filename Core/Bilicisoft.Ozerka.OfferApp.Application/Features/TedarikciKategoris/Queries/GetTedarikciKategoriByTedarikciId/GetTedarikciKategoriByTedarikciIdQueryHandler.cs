using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKategoris.Queries.GetTedarikciKategoriByTedarikciId
{
    public class GetTedarikciKategoriByTedarikciIdQueryHandler : IRequestHandler<GetTedarikciKategoriByTedarikciIdQueryRequest, SingleResponse<GetTedarikciKategoriByTedarikciIdQueryResponse>>
    {
        private readonly ITedarikciKategoriService _tedarikciKategoriService;
        private readonly IMapper _mapper;
        public GetTedarikciKategoriByTedarikciIdQueryHandler(ITedarikciKategoriService tedarikciKategoriService, IMapper mapper)
        {
            _mapper = mapper;
            _tedarikciKategoriService = tedarikciKategoriService;
        }

        public async Task<SingleResponse<GetTedarikciKategoriByTedarikciIdQueryResponse>> Handle(GetTedarikciKategoriByTedarikciIdQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _tedarikciKategoriService.ListCheckedAsync(request.UstKategoriId, request.TedarikciId, cancellationToken);
            var mapData = _mapper.Map<GetTedarikciKategoriByTedarikciIdQueryResponse>(data);
            return new SingleSuccessResponse<GetTedarikciKategoriByTedarikciIdQueryResponse>().Success(mapData);
        }
    }
}
