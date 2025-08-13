using AutoMapper;
using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Pozs;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Queries.GetPozById
{
    public class GetPozByIdQueryHandler : IRequestHandler<GetPozByIdQueryRequest, GetPozByIdQueryResponse>
    {
        private readonly IPozService _pozService;
        private readonly IMapper _mapper;

        public GetPozByIdQueryHandler(IPozService pozService, IMapper mapper)
        {
            _pozService = pozService;
            _mapper = mapper;
        }

        public async Task<GetPozByIdQueryResponse> Handle(GetPozByIdQueryRequest request, CancellationToken cancellationToken)
        {
            var poz = await _pozService.GetByIdAsync(request.Id, cancellationToken);
            var mappedData = _mapper.Map<PozListVM>(poz);

            return new GetPozByIdQueryResponse
            {
                Poz = mappedData
            };
        }
    }
}
