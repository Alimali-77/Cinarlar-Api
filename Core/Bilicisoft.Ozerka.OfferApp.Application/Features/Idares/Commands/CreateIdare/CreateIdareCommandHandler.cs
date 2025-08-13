using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Commands.CreateIdare
{
    public class CreateIdareCommandHandler : IRequestHandler<CreateIdareCommandRequest, SingleResponse<CreateIdareCommandResponse>>
    {
        private readonly IIdareService _idareService;
        private readonly IMapper _mapper;
        public CreateIdareCommandHandler(IIdareService idareService, IMapper mapper)
        {
            _idareService = idareService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<CreateIdareCommandResponse>> Handle(CreateIdareCommandRequest request, CancellationToken cancellationToken)
        {
            var mapData = _mapper.Map<Idare>(request);
            var data = await _idareService.CreateAsync(mapData, cancellationToken);
            return new SingleSuccessResponse<CreateIdareCommandResponse>().Success(new() { Id = data.id, Result = data.result });
        }
    }
}
