using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Kategoris.Queries.GetKategorisDropdown
{
    public class GetKategorisDropdownQueryHandler : IRequestHandler<GetKategorisDropdownQueryRequest, ListResponse<GetKategorisDropdownQueryResponse>>
    {
        private readonly IKategoriService _kategoriService;
        private readonly IMapper _mapper;
        public GetKategorisDropdownQueryHandler(IKategoriService kategoriService, IMapper mapper)
        {
            _mapper = mapper;
            _kategoriService = kategoriService;
        }

        public async Task<ListResponse<GetKategorisDropdownQueryResponse>> Handle(GetKategorisDropdownQueryRequest request, CancellationToken cancellationToken)
        {
            var datas = await _kategoriService.GetKategorisDropdownAsync(request.UstKategoriId);
            var mapDatas = _mapper.Map<List<GetKategorisDropdownQueryResponse>>(datas);
            return new ListSuccessResponse<GetKategorisDropdownQueryResponse>().Success(mapDatas);
        }
    }
}
