using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Commands.UpdatePozKitabi
{
    public class UpdatePozKitabiCommandHandler : IRequestHandler<UpdatePozKitabiCommandRequest, UpdatePozKitabiCommandResponse>
    {
        private readonly IPozService _pozService;
        private readonly IMapper _mapper;

        public UpdatePozKitabiCommandHandler(IPozService pozService, IMapper mapper)
        {
            _pozService = pozService;
            _mapper = mapper;
        }

        public async Task<UpdatePozKitabiCommandResponse> Handle(UpdatePozKitabiCommandRequest request, CancellationToken cancellationToken)
        {
            var pozKitabi = _mapper.Map<PozKitabi>(request);
            var isSuccess = await _pozService.UpdatePozKitabiAsync(pozKitabi, cancellationToken);

            return new UpdatePozKitabiCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}