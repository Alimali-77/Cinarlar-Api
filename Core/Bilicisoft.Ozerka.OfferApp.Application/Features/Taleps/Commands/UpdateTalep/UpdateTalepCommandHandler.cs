using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Taleps.Commands.UpdateTalep
{
    public class UpdateTalepCommandHandler : IRequestHandler<UpdateTalepCommandRequest, SingleResponse<UpdateTalepCommandResponse>>
    {
        private readonly ITalepService _talepService;
        private readonly IMapper _mapper;
        public UpdateTalepCommandHandler(
            ITalepService talepService,
            IMapper mapper)
        {
            _talepService = talepService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<UpdateTalepCommandResponse>> Handle(UpdateTalepCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<Talep>(request);
            bool data = await _talepService.UpdateAsync(mapModel, cancellationToken);
            return new SingleSuccessResponse<UpdateTalepCommandResponse>().Success(new() { Result = data });
        }
    }
}
