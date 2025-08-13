using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Commands.CreateIdare;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Idares.Commands.UpdateIdare
{
    public class UpdateIdareCommandHandler : IRequestHandler<UpdateIdareCommandRequest, SingleResponse<UpdateIdareCommandResponse>>
    {
        private readonly IIdareService _idareService;
        private readonly IMapper _mapper;
        public UpdateIdareCommandHandler(IIdareService idareService, IMapper mapper)
        {
            _idareService = idareService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<UpdateIdareCommandResponse>> Handle(UpdateIdareCommandRequest request, CancellationToken cancellationToken)
        {
            var mapData = _mapper.Map<Idare>(request);
            var result = await _idareService.UpdateAsync(mapData, cancellationToken);
            return new SingleSuccessResponse<UpdateIdareCommandResponse>().Success(new() { Result = result });
        }
    }
}
