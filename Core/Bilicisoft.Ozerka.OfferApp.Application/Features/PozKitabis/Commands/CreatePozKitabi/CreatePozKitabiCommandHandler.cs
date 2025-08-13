using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Commands.CreatePozKitabi
{
    public class CreatePozKitabiCommandHandler : IRequestHandler<CreatePozKitabiCommandRequest, CreatePozKitabiCommandResponse>
    {
        private readonly IPozService _pozService;
        private readonly IMapper _mapper;

        public CreatePozKitabiCommandHandler(IPozService pozService, IMapper mapper)
        {
            _pozService = pozService;
            _mapper = mapper;
        }

        public async Task<CreatePozKitabiCommandResponse> Handle(CreatePozKitabiCommandRequest request, CancellationToken cancellationToken)
        {
            var pozKitabi = _mapper.Map<PozKitabi>(request);
            var (isSuccess, id) = await _pozService.CreatePozKitabiAsync(pozKitabi, cancellationToken);

            return new CreatePozKitabiCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id
            };
        }
    }
}