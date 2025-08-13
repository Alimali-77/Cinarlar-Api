// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\Ihales\Commands\UpdateIhale\UpdateIhaleCommandHandler.cs

using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ihales.Commands.UpdateIhale
{
    public class UpdateIhaleCommandHandler : IRequestHandler<UpdateIhaleCommandRequest, UpdateIhaleCommandResponse>
    {
        private readonly IIhaleService _ihaleService;
        private readonly IMapper _mapper;

        public UpdateIhaleCommandHandler(IIhaleService ihaleService, IMapper mapper)
        {
            _ihaleService = ihaleService;
            _mapper = mapper;
        }

        public async Task<UpdateIhaleCommandResponse> Handle(UpdateIhaleCommandRequest request, CancellationToken cancellationToken)
        {
            var ihale = _mapper.Map<Ihale>(request);
            var (isSuccess, message) = await _ihaleService.UpdateAsync(ihale, cancellationToken);

            return new UpdateIhaleCommandResponse
            {
                IsSuccess = isSuccess,
                Message = message
            };
        }
    }
}