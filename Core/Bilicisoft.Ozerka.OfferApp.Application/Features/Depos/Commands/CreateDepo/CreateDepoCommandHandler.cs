using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Commands.CreateDepo
{
    public class CreateDepoCommandHandler : IRequestHandler<CreateDepoCommandRequest, SingleResponse<CreateDepoCommandResponse>>
    {
        private readonly IDepoService _depoService;
        private readonly IMapper _mapper;
        public CreateDepoCommandHandler(IDepoService depoService, IMapper mapper)
        {
            _depoService = depoService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<CreateDepoCommandResponse>> Handle(CreateDepoCommandRequest request, CancellationToken cancellationToken)
        {
            Depo depo = _mapper.Map<Depo>(request);
            var result = await _depoService.CreateAsync(depo, request.Sirkets, cancellationToken);
            return new SingleSuccessResponse<CreateDepoCommandResponse>().Success(new() { Id = result.id, Result = result.result });
        }
    }
}
