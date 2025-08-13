using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Commands.CreateMusteri
{
    public class CreateMusteriCommandHandler : IRequestHandler<CreateMusteriCommandRequest, CreateMusteriCommandResponse>
    {
        private readonly IMusteriService _musteriService;
        private readonly IMapper _mapper;

        public CreateMusteriCommandHandler(IMusteriService musteriService, IMapper mapper)
        {
            _musteriService = musteriService;
            _mapper = mapper;
        }

        public async Task<CreateMusteriCommandResponse> Handle(CreateMusteriCommandRequest request, CancellationToken cancellationToken)
        {
            var musteri = _mapper.Map<Musteri>(request);
            var (isSuccess, id) = await _musteriService.CreateAsync(musteri, cancellationToken);

            return new CreateMusteriCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}