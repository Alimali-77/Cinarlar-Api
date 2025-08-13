using AutoMapper;
using MediatR;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Commands.CreatePoz
{
    public class CreatePozCommandHandler : IRequestHandler<CreatePozCommandRequest, CreatePozCommandResponse>
    {
        private readonly IPozService _pozService;
        private readonly IMapper _mapper;

        public CreatePozCommandHandler(IPozService pozService, IMapper mapper)
        {
            _pozService = pozService;
            _mapper = mapper;
        }

        public async Task<CreatePozCommandResponse> Handle(CreatePozCommandRequest request, CancellationToken cancellationToken)
        {
            var poz = _mapper.Map<Poz>(request);
            var (isSuccess, id) = await _pozService.CreateAsync(poz, cancellationToken);

            return new CreatePozCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}
