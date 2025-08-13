using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;
using System.Collections.Generic;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Sirkets.Queries.GetAssociatedTedarikcis
{
    public class GetAssociatedTedarikcisQueryHandler : IRequestHandler<GetAssociatedTedarikcisQueryRequest, ListResponse<GetAssociatedTedarikcisQueryResponse>>
    {
        private readonly ISirketService _sirketService;
        private readonly IMapper _mapper;

        public GetAssociatedTedarikcisQueryHandler(ISirketService sirketService, IMapper mapper)
        {
            _sirketService = sirketService;
            _mapper = mapper;
        }

        public async Task<ListResponse<GetAssociatedTedarikcisQueryResponse>> Handle(GetAssociatedTedarikcisQueryRequest request, CancellationToken cancellationToken)
        {
            var associatedTedarikcis = await _sirketService.GetAssociatedTedarikcisAsync(request.SirketId, cancellationToken);
            var mappedData = _mapper.Map<List<GetAssociatedTedarikcisQueryResponse>>(associatedTedarikcis);

            return new ListSuccessResponse<GetAssociatedTedarikcisQueryResponse>().Success(mappedData);
        }
    }
}