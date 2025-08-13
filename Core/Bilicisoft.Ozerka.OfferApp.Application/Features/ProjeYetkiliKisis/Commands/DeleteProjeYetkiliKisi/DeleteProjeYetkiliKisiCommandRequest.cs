using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Commands.DeleteProjeYetkiliKisi
{
    public class DeleteProjeYetkiliKisiCommandRequest : IRequest<DeleteProjeYetkiliKisiCommandResponse>
    {
        public long Id { get; set; }
    }
}