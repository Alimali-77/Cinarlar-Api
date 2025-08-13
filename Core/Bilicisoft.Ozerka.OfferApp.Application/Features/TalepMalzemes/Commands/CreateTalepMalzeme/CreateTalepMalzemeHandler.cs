using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.TalepMalzemes.Commands.CreateTalepMalzeme
{
    public class CreateTalepMalzemeHandler : IRequestHandler<CreateTalepMalzemeRequest, SingleResponse<CreateTalepMalzemeResponse>>
    {
        private readonly ITalepMalzemeService _talepMalzemeService;
        private readonly IMapper _mapper;
        public CreateTalepMalzemeHandler(ITalepMalzemeService talepMalzemeService, IMapper mapper)
        {
            _talepMalzemeService = talepMalzemeService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<CreateTalepMalzemeResponse>> Handle(CreateTalepMalzemeRequest request, CancellationToken cancellationToken)
        {
            TalepMalzeme mapModel = _mapper.Map<TalepMalzeme>(request);
            var data = await _talepMalzemeService.CreateAsync(mapModel, request.TextMiktar, cancellationToken);
            return new SingleSuccessResponse<CreateTalepMalzemeResponse>().Success(new() { Id = data.id, Result = data.result });
        }
    }
}
