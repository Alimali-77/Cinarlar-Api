using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeDokumans.Commands.DeleteProjeDokuman
{

    public class DeleteProjeDokumanCommandHandler : IRequestHandler<DeleteProjeDokumanCommandRequest, DeleteProjeDokumanCommandResponse>
    {
        private readonly IProjeDokumanService _projeDokumanService;

        public DeleteProjeDokumanCommandHandler(IProjeDokumanService projeDokumanService)
        {
            _projeDokumanService = projeDokumanService;
        }

        public async Task<DeleteProjeDokumanCommandResponse> Handle(DeleteProjeDokumanCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _projeDokumanService.DeleteProjeDokumanAsync(request.Id, cancellationToken);

            return new DeleteProjeDokumanCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}