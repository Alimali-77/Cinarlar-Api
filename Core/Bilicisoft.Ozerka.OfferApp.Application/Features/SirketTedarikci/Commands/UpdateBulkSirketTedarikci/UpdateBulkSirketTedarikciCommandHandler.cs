// File: Bilicisoft.Ozerka.OfferApp.Application/Features/SirketTedarikcis/Commands/UpdateBulkSirketTedarikci/UpdateBulkSirketTedarikciCommandHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.UpdateBulkSirketTedarikci
{
    public class UpdateBulkSirketTedarikciCommandHandler : IRequestHandler<UpdateBulkSirketTedarikciCommandRequest, SingleResponse<UpdateBulkSirketTedarikciCommandResponse>>
    {
        private readonly ISirketTedarikciService _sirketTedarikciService;

        public UpdateBulkSirketTedarikciCommandHandler(ISirketTedarikciService sirketTedarikciService)
        {
            _sirketTedarikciService = sirketTedarikciService;
        }

        public async Task<SingleResponse<UpdateBulkSirketTedarikciCommandResponse>> Handle(UpdateBulkSirketTedarikciCommandRequest request, CancellationToken cancellationToken)
        {
            var result = await _sirketTedarikciService.UpdateBulkAsync(
                request.EntityId,
                request.IsSirket,
                request.RelatedIds,
                cancellationToken);

            return new SingleSuccessResponse<UpdateBulkSirketTedarikciCommandResponse>().Success(new() { Result = result });
        }
    }
}