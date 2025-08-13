using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Commands.DeleteKlasor
{
    public class DeleteKlasorCommandHandler : IRequestHandler<DeleteKlasorCommandRequest, DeleteKlasorCommandResponse>
    {
        private readonly IProjeDokumanService _projeDokumanService;

        public DeleteKlasorCommandHandler(IProjeDokumanService projeDokumanService)
        {
            _projeDokumanService = projeDokumanService;
        }

        public async Task<DeleteKlasorCommandResponse> Handle(DeleteKlasorCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _projeDokumanService.DeleteKlasorAsync(
                request.ProjeId, request.KlasorYolu, cancellationToken);

            return new DeleteKlasorCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}