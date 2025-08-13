using AutoMapper;
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.UpdateSirketTedarikci
{
    public class UpdateSirketTedarikciCommandHandler : IRequestHandler<UpdateSirketTedarikciCommandRequest, SingleResponse<UpdateSirketTedarikciCommandResponse>>
    {
        private readonly ISirketTedarikciService _sirketTedarikciService;
        private readonly IMapper _mapper;

        public UpdateSirketTedarikciCommandHandler(ISirketTedarikciService sirketTedarikciService, IMapper mapper)
        {
            _sirketTedarikciService = sirketTedarikciService;
            _mapper = mapper;
        }

        public async Task<SingleResponse<UpdateSirketTedarikciCommandResponse>> Handle(UpdateSirketTedarikciCommandRequest request, CancellationToken cancellationToken)
        {
            var model = _mapper.Map<SirketTedarikci>(request);
            var result = await _sirketTedarikciService.UpdateAsync(model, cancellationToken);

            return new SingleSuccessResponse<UpdateSirketTedarikciCommandResponse>().Success(new() { Result = result });
        }
    }
}
