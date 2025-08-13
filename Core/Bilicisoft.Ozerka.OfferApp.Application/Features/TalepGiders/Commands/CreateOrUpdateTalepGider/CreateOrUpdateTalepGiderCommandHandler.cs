using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepGiders.Commands.CreateOrUpdateTalepGider
{
    public class CreateOrUpdateTalepGiderCommandHandler : IRequestHandler<CreateOrUpdateTalepGiderCommandRequest, SingleResponse<CreateOrUpdateTalepGiderCommandResponse>>
    {
        private readonly ITalepGiderService _talepGiderService;
        private readonly IMapper _mapper;
        public CreateOrUpdateTalepGiderCommandHandler(
            ITalepGiderService talepGiderService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepGiderService = talepGiderService;
        }

        public async Task<SingleResponse<CreateOrUpdateTalepGiderCommandResponse>> Handle(CreateOrUpdateTalepGiderCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<TalepGider>(request);
            var data = await _talepGiderService.CreateOrUpdateAsync(mapModel, cancellationToken);
            return new SingleSuccessResponse<CreateOrUpdateTalepGiderCommandResponse>().Success(new() { Id = data.id, Result = data.result });
        }
    }
}
