using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetTedarikciFilter
{
    public class GetTedarikciFilterQueryHandler : IRequestHandler<GetTedarikciFilterQueryRequest, PagedResponse<GetTedarikciFilterQueryResponse>>
    {
        private readonly ITedarikciService _tedarikciService;
        private readonly IMapper _mapper;

        public GetTedarikciFilterQueryHandler(ITedarikciService tedarikciService, IMapper mapper)
        {
            _tedarikciService = tedarikciService;
            _mapper = mapper;
        }

        public async Task<PagedResponse<GetTedarikciFilterQueryResponse>> Handle(GetTedarikciFilterQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _tedarikciService.GetFilterAsync(
                request.Page,
                request.Size,
                request.Query,
                request.SearchModel,
                request.SirketId,
                cancellationToken);

            var mapData = _mapper.Map<List<GetTedarikciFilterQueryResponse>>(data.datas);

            return new PagedSuccessResponse<GetTedarikciFilterQueryResponse>().Success(mapData, request.Page, request.Size, data.totalCount);
        }
    }
}