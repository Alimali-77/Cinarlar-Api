

// File: Bilicisoft.Ozerka.OfferApp.Application/Features/SirketTedarikcis/Commands/DeleteSirketTedarikci/DeleteSirketTedarikciCommandHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.SirketTedarikcis.Commands.DeleteSirketTedarikci
{
    public class DeleteSirketTedarikciCommandHandler : IRequestHandler<DeleteSirketTedarikciCommandRequest, SingleResponse<DeleteSirketTedarikciCommandResponse>>
    {
        private readonly ISirketTedarikciService _sirketTedarikciService;

        public DeleteSirketTedarikciCommandHandler(ISirketTedarikciService sirketTedarikciService)
        {
            _sirketTedarikciService = sirketTedarikciService;
        }

        public async Task<SingleResponse<DeleteSirketTedarikciCommandResponse>> Handle(DeleteSirketTedarikciCommandRequest request, CancellationToken cancellationToken)
        {
            var result = await _sirketTedarikciService.DeleteAsync(request.Id, cancellationToken);

            return new SingleSuccessResponse<DeleteSirketTedarikciCommandResponse>().Success(new() { Result = result });
        }
    }
}
