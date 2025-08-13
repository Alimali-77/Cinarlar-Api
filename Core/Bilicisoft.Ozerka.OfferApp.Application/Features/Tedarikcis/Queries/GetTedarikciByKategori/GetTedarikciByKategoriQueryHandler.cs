using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciByKategori
{
    public class GetTedarikciByKategoriQueryHandler : IRequestHandler<GetTedarikciByKategoriQueryRequest, PagedResponse<GetTedarikciByKategoriQueryResponse>>
    {
        private readonly ITedarikciService _tedarikciService;
        private readonly ITalepMalzemeService _talepMalzemeService;
        private readonly IMapper _mapper;

        public GetTedarikciByKategoriQueryHandler(
            ITedarikciService tedarikciService,
            ITalepMalzemeService talepMalzemeService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepMalzemeService = talepMalzemeService;
            _tedarikciService = tedarikciService;
        }

        public async Task<PagedResponse<GetTedarikciByKategoriQueryResponse>> Handle(GetTedarikciByKategoriQueryRequest request, CancellationToken cancellationToken)
        {
            var _kategoris = await _talepMalzemeService.GetTalepKategorisByTalepIdAsync(request.TalepId, cancellationToken);
            var data = await _tedarikciService.GetFilterByKategoriAsync(
                request.Page,
                request.Size,
                _kategoris,
                request.SirketId,
                cancellationToken);

            var mapDatas = _mapper.Map<List<GetTedarikciByKategoriQueryResponse>>(data.datas);

            return new PagedSuccessResponse<GetTedarikciByKategoriQueryResponse>().Success(mapDatas, request.Page, request.Size, data.totalCount);
        }
    }
}
