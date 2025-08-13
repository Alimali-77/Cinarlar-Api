using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTekliTalepFilter;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeklifTaleps.Queries.GetTeklifTalepFilter
{
    public class GetTeklifTalepFilterQueryHandler : IRequestHandler<GetTeklifTalepFilterQueryRequest, PagedResponse<GetTeklifTalepFilterQueryResponse>>
    {
        private readonly ITalepTeklifService _talepTeklifService;
        private readonly IMapper _mapper;
        public GetTeklifTalepFilterQueryHandler(
            ITalepTeklifService talepTeklifService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepTeklifService = talepTeklifService;
        }

        public async Task<PagedResponse<GetTeklifTalepFilterQueryResponse>> Handle(GetTeklifTalepFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _talepTeklifService
                .GetTalepTeklifsFilterAsync(request.Page, request.Size, request.TalepId, request.TedarikciId, request.IsSelect, request.SantiyeId, request.DepoId, cancellationToken);
            var mapDatas = _mapper.Map<List<GetTeklifTalepFilterQueryResponse>>(data.datas);
            return new PagedSuccessResponse<GetTeklifTalepFilterQueryResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
