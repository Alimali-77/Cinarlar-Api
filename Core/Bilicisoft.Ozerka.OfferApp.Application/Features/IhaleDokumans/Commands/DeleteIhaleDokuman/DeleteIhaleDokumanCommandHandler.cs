using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IhaleDokumans.Commands.DeleteIhaleDokuman
{
    public class DeleteIhaleDokumanCommandHandler : IRequestHandler<DeleteIhaleDokumanCommandRequest, DeleteIhaleDokumanCommandResponse>
    {
        private readonly IIhaleService _ihaleService;

        public DeleteIhaleDokumanCommandHandler(IIhaleService ihaleService)
        {
            _ihaleService = ihaleService;
        }

        public async Task<DeleteIhaleDokumanCommandResponse> Handle(DeleteIhaleDokumanCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _ihaleService.DeleteIhaleDokumanAsync(request.Id, cancellationToken);

            return new DeleteIhaleDokumanCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}
