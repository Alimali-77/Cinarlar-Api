using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TedarikciKisis.Commands.CreateTedarikciKisi
{
    public class CreateTedarikciKisiCommandHandler : IRequestHandler<CreateTedarikciKisiCommandRequest, SingleResponse<CreateTedarikciKisiCommandResponse>>
    {
        private readonly ITedarikciKisiService _tedarikciKisiService;
        private readonly IMapper _mapper;
        public CreateTedarikciKisiCommandHandler(ITedarikciKisiService tedarikciKisiService, IMapper mapper)
        {
            _tedarikciKisiService = tedarikciKisiService;
            _mapper = mapper;
        }
        public async Task<SingleResponse<CreateTedarikciKisiCommandResponse>> Handle(CreateTedarikciKisiCommandRequest request, CancellationToken cancellationToken)
        {
            TedarikciKisi mapModel = _mapper.Map<TedarikciKisi>(request);
            var data = await _tedarikciKisiService.CreateAsync(mapModel, cancellationToken);
            return new SingleSuccessResponse<CreateTedarikciKisiCommandResponse>().Success(new() { Id = data.id, Result = data.result });
        }
    }
}
