
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.SetPrimarySirketTedarikci
{
    public class SetPrimarySirketTedarikciCommandHandler : IRequestHandler<SetPrimarySirketTedarikciCommandRequest, SingleResponse<SetPrimarySirketTedarikciCommandResponse>>
    {
        private readonly ISirketTedarikciService _sirketTedarikciService;

        public SetPrimarySirketTedarikciCommandHandler(ISirketTedarikciService sirketTedarikciService)
        {
            _sirketTedarikciService = sirketTedarikciService;
        }

        public async Task<SingleResponse<SetPrimarySirketTedarikciCommandResponse>> Handle(SetPrimarySirketTedarikciCommandRequest request, CancellationToken cancellationToken)
        {
            var result = await _sirketTedarikciService.SetPrimaryRelationshipAsync(request.Id, cancellationToken);

            return new SingleSuccessResponse<SetPrimarySirketTedarikciCommandResponse>().Success(new() { Result = result });
        }
    }
}