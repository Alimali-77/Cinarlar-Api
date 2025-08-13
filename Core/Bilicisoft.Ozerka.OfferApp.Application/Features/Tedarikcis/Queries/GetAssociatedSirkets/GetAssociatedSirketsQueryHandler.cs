using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Tedarikcis.Queries.GetAssociatedSirkets
{
    public class GetAssociatedSirketsQueryHandler : IRequestHandler<GetAssociatedSirketsQueryRequest, ListResponse<GetAssociatedSirketsQueryResponse>>
    {
        private readonly ITedarikciService _tedarikciService;
        private readonly IMapper _mapper;

        public GetAssociatedSirketsQueryHandler(ITedarikciService tedarikciService, IMapper mapper)
        {
            _tedarikciService = tedarikciService;
            _mapper = mapper;
        }

        public async Task<ListResponse<GetAssociatedSirketsQueryResponse>> Handle(GetAssociatedSirketsQueryRequest request, CancellationToken cancellationToken)
        {
            var associatedSirkets = await _tedarikciService.GetAssociatedSirketsAsync(request.TedarikciId, cancellationToken);
            var mappedData = _mapper.Map<List<GetAssociatedSirketsQueryResponse>>(associatedSirkets);

            return new ListSuccessResponse<GetAssociatedSirketsQueryResponse>().Success(mappedData);
        }
    }
}