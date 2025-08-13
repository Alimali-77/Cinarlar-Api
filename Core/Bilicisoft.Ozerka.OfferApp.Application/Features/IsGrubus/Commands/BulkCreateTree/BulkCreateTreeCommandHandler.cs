// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\IsGrubus\Commands\BulkCreateTree\BulkCreateTreeCommandHandler.cs
using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.BulkCreateTree
{
    public class BulkCreateTreeCommandHandler : IRequestHandler<BulkCreateTreeCommandRequest, BulkCreateTreeCommandResponse>
    {
        private readonly IIsGrubuService _isGrubuService;

        public BulkCreateTreeCommandHandler(IIsGrubuService isGrubuService)
        {
            _isGrubuService = isGrubuService;
        }

        public async Task<BulkCreateTreeCommandResponse> Handle(BulkCreateTreeCommandRequest request, CancellationToken cancellationToken)
        {
            var result = await _isGrubuService.BulkCreateTreeAsync(request.Model, cancellationToken);

            return new BulkCreateTreeCommandResponse
            {
                Result = result
            };
        }
    }
}