using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Queries.GetSirketTedarikcisByTedarikci
{
    public class GetSirketTedarikcisByTedarikciQueryHandler : IRequestHandler<GetSirketTedarikcisByTedarikciQueryRequest, ListResponse<GetSirketTedarikcisByTedarikciQueryResponse>>
    {
        private readonly ISirketTedarikciService _sirketTedarikciService;
        private readonly IMapper _mapper;

        public GetSirketTedarikcisByTedarikciQueryHandler(ISirketTedarikciService sirketTedarikciService, IMapper mapper)
        {
            _sirketTedarikciService = sirketTedarikciService;
            _mapper = mapper;
        }

        public async Task<ListResponse<GetSirketTedarikcisByTedarikciQueryResponse>> Handle(GetSirketTedarikcisByTedarikciQueryRequest request, CancellationToken cancellationToken)
        {
            var data = await _sirketTedarikciService.GetByTedarikciIdAsync(request.TedarikciId, cancellationToken);
            var mappedData = _mapper.Map<List<GetSirketTedarikcisByTedarikciQueryResponse>>(data);

            return new ListSuccessResponse<GetSirketTedarikcisByTedarikciQueryResponse>().Success(mappedData);
        }
    }
}