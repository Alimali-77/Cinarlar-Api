using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.SendToApproval
{

    public class SendToApprovalCommandHandler : IRequestHandler<SendToApprovalCommandRequest, SendToApprovalCommandResponse>
    {
        private readonly IProjeService _projeService;

        public SendToApprovalCommandHandler(IProjeService projeService)
        {
            _projeService = projeService;
        }

        public async Task<SendToApprovalCommandResponse> Handle(SendToApprovalCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _projeService.SendToApprovalAsync(
                request.ProjeId, request.Aciklama, cancellationToken);

            return new SendToApprovalCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}