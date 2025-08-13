// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\IsGrubus\Commands\CloneTree\CloneTreeCommandHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.CloneTree
{
    public class CloneTreeCommandHandler : IRequestHandler<CloneTreeCommandRequest, CloneTreeCommandResponse>
    {
        private readonly IIsGrubuService _isGrubuService;

        public CloneTreeCommandHandler(IIsGrubuService isGrubuService)
        {
            _isGrubuService = isGrubuService;
        }

        public async Task<CloneTreeCommandResponse> Handle(CloneTreeCommandRequest request, CancellationToken cancellationToken)
        {
            var result = await _isGrubuService.CloneTreeAsync(request.Model, cancellationToken);

            return new CloneTreeCommandResponse
            {
                Result = result
            };
        }
    }
}