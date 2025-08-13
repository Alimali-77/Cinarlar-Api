using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciSubes.Commands.CreateTedarikciSube
{
    public class CreateTedarikciSubeCommandHandler : IRequestHandler<CreateTedarikciSubeCommandRequest, SingleResponse<CreateTedarikciSubeCommandResponse>>
    {
        private readonly ITedarikciSubeService _tedarikciSubeService;
        private readonly IMapper _mapper;
        public CreateTedarikciSubeCommandHandler(ITedarikciSubeService tedarikciSubeService, IMapper mapper)
        {
            _mapper = mapper;
            _tedarikciSubeService = tedarikciSubeService;
        }
        public async Task<SingleResponse<CreateTedarikciSubeCommandResponse>> Handle(CreateTedarikciSubeCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<TedarikciSube>(request);
            var data = await _tedarikciSubeService.CreateAsync(mapModel, cancellationToken);
            return new SingleSuccessResponse<CreateTedarikciSubeCommandResponse>().Success(new() { Id = data.id, Result = data.result });
        }
    }
}
