using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.MoveIsGrubu
{
    public class MoveIsGrubuCommandHandler : IRequestHandler<MoveIsGrubuCommandRequest, MoveIsGrubuCommandResponse>
    {
        private readonly IIsGrubuService _isGrubuService;

        public MoveIsGrubuCommandHandler(IIsGrubuService isGrubuService)
        {
            _isGrubuService = isGrubuService;
        }

        public async Task<MoveIsGrubuCommandResponse> Handle(MoveIsGrubuCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _isGrubuService.MoveAsync(request.Id, request.NewParentId, request.NewSira, cancellationToken);

            return new MoveIsGrubuCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}