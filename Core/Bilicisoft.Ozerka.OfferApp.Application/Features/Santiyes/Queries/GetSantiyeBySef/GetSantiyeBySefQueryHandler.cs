using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Santiyes.Queries.GetSantiyeBySef
{
    public class GetSantiyeBySefQueryHandler : IRequestHandler<GetSantiyeBySefQueryRequest, ListResponse<GetSantiyeBySefQueryResponse>>
    {
        private readonly ISantiyeService _santiyeService;
        private readonly IMapper _mapper;
        public GetSantiyeBySefQueryHandler(ISantiyeService santiyeService, IMapper mapper)
        {
            _santiyeService = santiyeService;
            _mapper = mapper;
        }
        // Santiye Şefinin yetkili olduğu şantiyelerin listelenmesi yapılacak.
        public async Task<ListResponse<GetSantiyeBySefQueryResponse>> Handle(GetSantiyeBySefQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _santiyeService.GetSantiyesBySefAsync(request.All, cancellationToken);
            var mapDatas = _mapper.Map<List<GetSantiyeBySefQueryResponse>>(datas);
            return new ListSuccessResponse<GetSantiyeBySefQueryResponse>().Success(mapDatas);
        }
    }
}
