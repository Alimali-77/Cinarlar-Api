using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoBySantiye
{
    public class GetDepoBySantiyeQueryHandler : IRequestHandler<GetDepoBySantiyeQueryRequest, ListResponse<GetDepoBySantiyeQueryResponse>>
    {
        private readonly ISantiyeService _santiyeService;
        private readonly IDepoService _depoService;
        private readonly IMapper _mapper;
        public GetDepoBySantiyeQueryHandler(ISantiyeService santiyeService, IDepoService depoService, IMapper mapper)
        {
            _santiyeService = santiyeService;
            _depoService = depoService;
            _mapper = mapper;
        }
        // İlgili şantiyenin , şirketilerinin depoları listelenecek
        public async Task<ListResponse<GetDepoBySantiyeQueryResponse>> Handle(GetDepoBySantiyeQueryRequest request, CancellationToken cancellationToken)
        {
            var _santiyeSirkets = await _santiyeService.GetSantiyeSirketsBySantiyeIdAsync(request.SantiyeId);
            var datas = await _depoService.GetDeposBySirkets(_santiyeSirkets, cancellationToken);
            var mapDatas = _mapper.Map<List<GetDepoBySantiyeQueryResponse>>(datas);
            return new ListSuccessResponse<GetDepoBySantiyeQueryResponse>().Success(mapDatas);
        }
    }
}
