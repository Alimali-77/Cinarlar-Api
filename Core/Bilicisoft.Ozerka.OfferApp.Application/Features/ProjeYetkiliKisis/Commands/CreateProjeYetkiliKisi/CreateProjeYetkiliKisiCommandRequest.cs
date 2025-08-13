using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Commands.CreateProjeYetkiliKisi
{
    public class CreateProjeYetkiliKisiCommandRequest : IRequest<CreateProjeYetkiliKisiCommandResponse>
    {
        public long ProjeId { get; set; }
        public long UserId { get; set; }
        public EnumProjeRolu EnumProjeRolu { get; set; }
        public string OzelNot { get; set; }
    }
}