using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Commands.CreateKlasor
{
    public class CreateKlasorCommandHandler : IRequestHandler<CreateKlasorCommandRequest, CreateKlasorCommandResponse>
    {
        private readonly IProjeDokumanService _projeDokumanService;

        public CreateKlasorCommandHandler(IProjeDokumanService projeDokumanService)
        {
            _projeDokumanService = projeDokumanService;
        }

        public async Task<CreateKlasorCommandResponse> Handle(CreateKlasorCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _projeDokumanService.CreateKlasorAsync(
                request.ProjeId, request.KlasorYolu, request.KlasorAdi, cancellationToken);

            return new CreateKlasorCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}
