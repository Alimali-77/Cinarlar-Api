using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Commands.UpdatePoz
{
    public class UpdatePozCommandHandler : IRequestHandler<UpdatePozCommandRequest, UpdatePozCommandResponse>
    {
        private readonly IPozService _pozService;
        private readonly IMapper _mapper;

        public UpdatePozCommandHandler(IPozService pozService, IMapper mapper)
        {
            _pozService = pozService;
            _mapper = mapper;
        }

        public async Task<UpdatePozCommandResponse> Handle(UpdatePozCommandRequest request, CancellationToken cancellationToken)
        {
            var poz = _mapper.Map<Poz>(request);
            var isSuccess = await _pozService.UpdateAsync(poz, cancellationToken);

            return new UpdatePozCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}