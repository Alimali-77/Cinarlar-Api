using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemeDetayYorums.Commands.CreateTalepMalzemeDetayYorum
{
    public class CreateTalepMalzemeDetayYorumCommandHandler : IRequestHandler<CreateTalepMalzemeDetayYorumCommandRequest, SingleResponse<CreateTalepMalzemeDetayYorumCommandResponse>>
    {
        private readonly ITalepMalzemeDetayYorumService _talepMalzemeDetayYorumService;
        private readonly IMapper _mapper;
        public CreateTalepMalzemeDetayYorumCommandHandler(
            ITalepMalzemeDetayYorumService talepMalzemeDetayYorumService,
            IMapper mapper)
        {
            _mapper = mapper;
            _talepMalzemeDetayYorumService = talepMalzemeDetayYorumService;
        }

        public async Task<SingleResponse<CreateTalepMalzemeDetayYorumCommandResponse>> Handle(CreateTalepMalzemeDetayYorumCommandRequest request, CancellationToken cancellationToken)
        {
            var mapModel = _mapper.Map<TalepMalzemeDetayYorum>(request);
            var data = await _talepMalzemeDetayYorumService.CreateAsync(mapModel, cancellationToken);
            return new SingleSuccessResponse<CreateTalepMalzemeDetayYorumCommandResponse>().Success(new() { Id = data.id, Result = data.result });
        }
    }
}
