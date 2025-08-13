// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\Ihales\Commands\CreateIhale\CreateIhaleCommandHandler.cs

using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Commands.CreateIhale
{
    public class CreateIhaleCommandHandler : IRequestHandler<CreateIhaleCommandRequest, CreateIhaleCommandResponse>
    {
        private readonly IIhaleService _ihaleService;
        private readonly IMapper _mapper;

        public CreateIhaleCommandHandler(IIhaleService ihaleService, IMapper mapper)
        {
            _ihaleService = ihaleService;
            _mapper = mapper;
        }

        public async Task<CreateIhaleCommandResponse> Handle(CreateIhaleCommandRequest request, CancellationToken cancellationToken)
        {
            var ihale = _mapper.Map<Ihale>(request);
            var (isSuccess, id, message) = await _ihaleService.CreateAsync(ihale, cancellationToken);

            return new CreateIhaleCommandResponse
            {
                IsSuccess = isSuccess,
                Id = id,
                Message = message
            };
        }
    }
}