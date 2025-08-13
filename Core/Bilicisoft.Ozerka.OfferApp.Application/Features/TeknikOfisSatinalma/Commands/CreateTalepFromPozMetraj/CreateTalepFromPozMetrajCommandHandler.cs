using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.YaklasikMaliyets;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TeknikOfisSatinalma.Commands.CreateTalepFromPozMetraj
{
    public class CreateTalepFromPozMetrajCommandHandler : IRequestHandler<CreateTalepFromPozMetrajCommandRequest, CreateTalepFromPozMetrajCommandResponse>
    {
        private readonly ITeknikOfisSatinalmaService _teknikOfisSatinalmaService;
        private readonly IMapper _mapper;

        public CreateTalepFromPozMetrajCommandHandler(ITeknikOfisSatinalmaService teknikOfisSatinalmaService, IMapper mapper)
        {
            _teknikOfisSatinalmaService = teknikOfisSatinalmaService;
            _mapper = mapper;
        }

        public async Task<CreateTalepFromPozMetrajCommandResponse> Handle(CreateTalepFromPozMetrajCommandRequest request, CancellationToken cancellationToken)
        {
            var pozMetrajTaleps = await _teknikOfisSatinalmaService.CreateTalepFromPozMetrajAsync(request.PozMetrajIds, cancellationToken);
            var mappedData = _mapper.Map<List<PozMetrajTalepVM>>(pozMetrajTaleps);

            return new CreateTalepFromPozMetrajCommandResponse
            {
                IsSuccess = pozMetrajTaleps.Count > 0,
                PozMetrajTaleps = mappedData
            };
        }
    }
}