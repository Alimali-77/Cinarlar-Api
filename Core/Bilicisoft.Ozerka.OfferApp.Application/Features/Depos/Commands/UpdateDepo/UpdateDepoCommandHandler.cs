using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Commands.UpdateDepo
{
    public class UpdateDepoCommandHandler : IRequestHandler<UpdateDepoCommandRequest, SingleResponse<UpdateDepoCommandResponse>>
    {
        private readonly IDepoService _depoService;
        private readonly IMapper _mapper;
        public UpdateDepoCommandHandler(IDepoService depoService, IMapper mapper)
        {
            _depoService = depoService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<UpdateDepoCommandResponse>> Handle(UpdateDepoCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<Depo>(request);
            bool result = await _depoService.UpdateAsync(mapModel, request.Sirkets, cancellationToken);
            return new SingleSuccessResponse<UpdateDepoCommandResponse>().Success(new() { Result = result });
        }
    }
}
