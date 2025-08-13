using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikcisBySirket
{
    public class GetSirketTedarikcisBySirketQueryHandler : IRequestHandler<GetSirketTedarikcisBySirketQueryRequest, ListResponse<GetSirketTedarikcisBySirketQueryResponse>>
    {
        private readonly ISirketTedarikciService _sirketTedarikciService;
        private readonly IMapper _mapper;

        public GetSirketTedarikcisBySirketQueryHandler(ISirketTedarikciService sirketTedarikciService, IMapper mapper)
        {
            _sirketTedarikciService = sirketTedarikciService;
            _mapper = mapper;
        }

        public async Task<ListResponse<GetSirketTedarikcisBySirketQueryResponse>> Handle(GetSirketTedarikcisBySirketQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _sirketTedarikciService.GetBySirketIdAsync(request.SirketId, cancellationToken);
            var mappedData = _mapper.Map<List<GetSirketTedarikcisBySirketQueryResponse>>(data);

            return new ListSuccessResponse<GetSirketTedarikcisBySirketQueryResponse>().Success(mappedData);
        }
    }
}