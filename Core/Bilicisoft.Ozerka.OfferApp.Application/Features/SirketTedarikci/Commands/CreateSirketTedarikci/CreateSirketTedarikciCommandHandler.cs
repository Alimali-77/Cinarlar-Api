using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.CreateSirketTedarikci
{
    public class CreateSirketTedarikciCommandHandler : IRequestHandler<CreateSirketTedarikciCommandRequest, SingleResponse<CreateSirketTedarikciCommandResponse>>
    {
        private readonly ISirketTedarikciService _sirketTedarikciService;
        private readonly IMapper _mapper;

        public CreateSirketTedarikciCommandHandler(ISirketTedarikciService sirketTedarikciService, IMapper mapper)
        {
            _sirketTedarikciService = sirketTedarikciService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<CreateSirketTedarikciCommandResponse>> Handle(CreateSirketTedarikciCommandRequest request, CancellationToken cancellationToken)
        {
            var model = _mapper.Map<SirketTedarikci>(request);
            var result = await _sirketTedarikciService.CreateAsync(model, cancellationToken);

            return new SingleSuccessResponse<CreateSirketTedarikciCommandResponse>().Success(new()
            {
                Id = result.id,
                Result = result.result
            });
        }
    }
}