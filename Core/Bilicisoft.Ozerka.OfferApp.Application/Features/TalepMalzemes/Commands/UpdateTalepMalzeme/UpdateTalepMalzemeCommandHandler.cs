using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.UpdateTalepMalzeme
{
    public class UpdateTalepMalzemeCommandHandler : IRequestHandler<UpdateTalepMalzemeCommandRequest, SingleResponse<UpdateTalepMalzemeCommandResponse>>
    {
        private readonly ITalepMalzemeService _talepMalzemeService;
        private readonly IMapper _mapper;
        public UpdateTalepMalzemeCommandHandler(ITalepMalzemeService talepMalzemeService, IMapper mapper)
        {
            _talepMalzemeService = talepMalzemeService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<UpdateTalepMalzemeCommandResponse>> Handle(UpdateTalepMalzemeCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<TalepMalzeme>(request);
            bool result = await _talepMalzemeService.UpdateAsync(mapModel, request.TextMiktar, cancellationToken);
            return new SingleSuccessResponse<UpdateTalepMalzemeCommandResponse>().Success(new() { Result = result });
        }
    }
}
