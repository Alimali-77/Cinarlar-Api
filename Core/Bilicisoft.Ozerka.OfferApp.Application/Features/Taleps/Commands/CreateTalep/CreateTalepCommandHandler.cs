using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.CreateTalep
{
    public class CreateTalepCommandHandler : IRequestHandler<CreateTalepCommandRequest, SingleResponse<CreateTalepCommandResponse>>
    {
        private readonly ITalepService _talepService;
        private readonly IMapper _mapper;
        public CreateTalepCommandHandler(ITalepService talepService, IMapper mapper)
        {
            _mapper = mapper;
            _talepService = talepService;
        }

        public async Task<SingleResponse<CreateTalepCommandResponse>> Handle(CreateTalepCommandRequest request, CancellationToken cancellationToken)
        {
            Talep mapModel = _mapper.Map<Talep>(request);
            var data = await _talepService.CreateAsync(mapModel, cancellationToken);
            return new SingleSuccessResponse<CreateTalepCommandResponse>().Success(new() { Id = data.id, Result = data.result });
        }
    }
}
