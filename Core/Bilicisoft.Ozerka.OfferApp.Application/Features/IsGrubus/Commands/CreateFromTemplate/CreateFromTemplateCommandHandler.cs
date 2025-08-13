using Bilicisoft.Ozerka.OfferApp.Application.Abstractions.Services;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.CreateFromTemplate
{
    public class CreateFromTemplateCommandHandler : IRequestHandler<CreateFromTemplateCommandRequest, CreateFromTemplateCommandResponse>
    {
        private readonly IIsGrubuService _isGrubuService;

        public CreateFromTemplateCommandHandler(IIsGrubuService isGrubuService)
        {
            _isGrubuService = isGrubuService;
        }

        public async Task<CreateFromTemplateCommandResponse> Handle(CreateFromTemplateCommandRequest request, CancellationToken cancellationToken)
        {
            var isSuccess = await _isGrubuService.CreateFromTemplateAsync(request.ProjeId, request.TemplateName, cancellationToken);

            return new CreateFromTemplateCommandResponse
            {
                IsSuccess = isSuccess
            };
        }
    }
}