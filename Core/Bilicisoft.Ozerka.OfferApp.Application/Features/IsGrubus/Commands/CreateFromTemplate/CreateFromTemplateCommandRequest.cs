using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.IsGrublari.Commands.CreateFromTemplate
{
    public class CreateFromTemplateCommandRequest : IRequest<CreateFromTemplateCommandResponse>
    {
        public long ProjeId { get; set; }
        public string TemplateName { get; set; } = "";
    }
}