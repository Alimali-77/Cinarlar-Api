using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;
using Microsoft.Extensions.Logging;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.ApproveProje
{
    public class ApproveProjeCommandHandler : IRequestHandler<ApproveProjeCommandRequest, ApproveProjeCommandResponse>
    {
        private readonly IProjeService _projeService;
        private readonly ILogger<ApproveProjeCommandHandler> _logger;

        public ApproveProjeCommandHandler(IProjeService projeService, ILogger<ApproveProjeCommandHandler> logger)
        {
            _projeService = projeService;
            _logger = logger;
        }

        public async Task<ApproveProjeCommandResponse> Handle(ApproveProjeCommandRequest request, CancellationToken cancellationToken)
        {
            try
            {
                _logger.LogInformation("Handling approval request for project ID {ProjeId}, approved: {IsApproved}, approver: {OnaylayanId}",
                    request.ProjeId, request.IsApproved, request.OnaylayanId);

                var isSuccess = await _projeService.ApproveProjeAsync(
                    request.ProjeId,
                    request.OnaylayanId,
                    request.OnayTuru,
                    request.Aciklama,
                    request.IsApproved,
                    cancellationToken);

                if (isSuccess)
                {
                    _logger.LogInformation("Successfully processed approval for project ID {ProjeId}", request.ProjeId);
                }
                else
                {
                    _logger.LogWarning("Failed to process approval for project ID {ProjeId}", request.ProjeId);
                }

                return new ApproveProjeCommandResponse
                {
                    IsSuccess = isSuccess
                };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error in ApproveProjeCommandHandler for project ID {ProjeId}", request.ProjeId);
                return new ApproveProjeCommandResponse
                {
                    IsSuccess = false
                };
            }
        }
    }
}