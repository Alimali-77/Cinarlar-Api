using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyesBySirketId
{
    public class GetSantiyesBySirketIdQueryHandler : IRequestHandler<GetSantiyesBySirketIdQueryRequest, ListResponse<GetSantiyesBySirketIdQueryResponse>>
    {
        private readonly ISantiyeService _santiyeService;
        private readonly IMapper _mapper;

        public GetSantiyesBySirketIdQueryHandler(ISantiyeService santiyeService, IMapper mapper)
        {
            _santiyeService = santiyeService;
            _mapper = mapper;
        }

        public async Task<ListResponse<GetSantiyesBySirketIdQueryResponse>> Handle(GetSantiyesBySirketIdQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _santiyeService.GetSantiyesBySirketIdAsync(request.SirketId, cancellationToken);
            var mapDatas = _mapper.Map<List<GetSantiyesBySirketIdQueryResponse>>(datas);
            return new ListSuccessResponse<GetSantiyesBySirketIdQueryResponse>().Success(mapDatas);
        }
    }
}