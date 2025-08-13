using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Pozs.Commands.UpdateBulkPrices
{
    public class UpdateBulkPricesCommandHandler : IRequestHandler<UpdateBulkPricesCommandRequest, UpdateBulkPricesCommandResponse>
    {
        private readonly IPozService _pozService;

        public UpdateBulkPricesCommandHandler(IPozService pozService)
        {
            _pozService = pozService;
        }

        public async Task<UpdateBulkPricesCommandResponse> Handle(UpdateBulkPricesCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _pozService.UpdateBulkPricesAsync(
                request.PozKitabiId, request.Oran, cancellationToken);

            return new UpdateBulkPricesCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}