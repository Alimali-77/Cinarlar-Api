using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Queries.GetPozKitabis
{
    public class GetPozKitabisQueryHandler : IRequestHandler<GetPozKitabisQueryRequest, List<GetPozKitabisQueryResponse>>
    {
        private readonly IPozService _pozService;
        private readonly IMapper _mapper;

        public GetPozKitabisQueryHandler(IPozService pozService, IMapper mapper)
        {
            _pozService = pozService;
            _mapper = mapper;
        }

        public async Task<List<GetPozKitabisQueryResponse>> Handle(GetPozKitabisQueryRequest request, CancellationToken cancellationToken)
        {
            var pozKitabis = await _pozService.GetPozKitabisAsync(cancellationToken);
            return _mapper.Map<List<GetPozKitabisQueryResponse>>(pozKitabis);
        }
    }
}