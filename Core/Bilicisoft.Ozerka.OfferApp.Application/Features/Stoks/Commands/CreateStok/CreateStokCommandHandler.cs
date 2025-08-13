using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Commands.CreateStok
{
    public class CreateStokCommandHandler : IRequestHandler<CreateStokCommandRequest, SingleResponse<CreateStokCommandResponse>>
    {
        private readonly IStokService _stokService;
        private readonly IMapper _mapper;
        public CreateStokCommandHandler(IStokService stokService, IMapper mapper)
        {
            _mapper = mapper;
            _stokService = stokService;
        }

        public async Task<SingleResponse<CreateStokCommandResponse>> Handle(CreateStokCommandRequest request, CancellationToken cancellationToken)
        {
            DepoMalzemeStok mapModel = _mapper.Map<DepoMalzemeStok>(request);
            var result = await _stokService.CreateAsync(mapModel, cancellationToken);
            return new SingleSuccessResponse<CreateStokCommandResponse>().Success(new() { Id = result.id, Result = result.result });
        }
    }
}
