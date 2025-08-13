using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Ilces.Commands.DeleteIlce
{
    public class DeleteIlceCommandHandler : IRequestHandler<DeleteIlceCommandRequest, DeleteIlceCommandResponse>
    {
        private readonly IIlceService _ilceService;

        public DeleteIlceCommandHandler(IIlceService ilceService)
        {
            _ilceService = ilceService;
        }

        public async Task<DeleteIlceCommandResponse> Handle(DeleteIlceCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _ilceService.DeleteAsync(request.Id, cancellationToken);

            return new DeleteIlceCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}