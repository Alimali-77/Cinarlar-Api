using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeknikOfisSatinalma.Queries.GetPozMetrajTaleps
{
    public class GetPozMetrajTalepsQueryHandler : IRequestHandler<GetPozMetrajTalepsQueryRequest, GetPozMetrajTalepsQueryResponse>
    {
        private readonly ITeknikOfisSatinalmaService _teknikOfisSatinalmaService;
        private readonly IMapper _mapper;

        public GetPozMetrajTalepsQueryHandler(ITeknikOfisSatinalmaService teknikOfisSatinalmaService, IMapper mapper)
        {
            _teknikOfisSatinalmaService = teknikOfisSatinalmaService;
            _mapper = mapper;
        }

        public async Task<GetPozMetrajTalepsQueryResponse> Handle(GetPozMetrajTalepsQueryRequest request, CancellationToken cancellationToken)
        {
            var pozMetrajTaleps = await _teknikOfisSatinalmaService.GetPozMetrajTalepsAsync(request.TalepId, cancellationToken);
            var mappedData = _mapper.Map<List<PozMetrajTalepVM>>(pozMetrajTaleps);

            return new GetPozMetrajTalepsQueryResponse
            {
                PozMetrajTaleps = mappedData
            };
        }
    }
}