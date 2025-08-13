using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.ProjeYetkiliKisis.Commands.UpdateProjeYetkiliKisi
{
    public class UpdateProjeYetkiliKisiCommandRequest : IRequest<UpdateProjeYetkiliKisiCommandResponse>
    {
        public long Id { get; set; }
        public long ProjeId { get; set; }
        public long UserId { get; set; }
        public EnumProjeRolu EnumProjeRolu { get; set; }
        public string OzelNot { get; set; }
    }
}
