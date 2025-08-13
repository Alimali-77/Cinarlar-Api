using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.DeleteIsGrubu
{
    public class DeleteIsGrubuCommandHandler : IRequestHandler<DeleteIsGrubuCommandRequest, DeleteIsGrubuCommandResponse>
    {
        private readonly IIsGrubuService _isGrubuService;

        public DeleteIsGrubuCommandHandler(IIsGrubuService isGrubuService)
        {
            _isGrubuService = isGrubuService;
        }

        public async Task<DeleteIsGrubuCommandResponse> Handle(DeleteIsGrubuCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _isGrubuService.DeleteAsync(request.Id, cancellationToken);

            return new DeleteIsGrubuCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}