using Bilicisoft.Ozerka.OfferApp.Application.Wrappers;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.UserNots.Commands.CreateUserNot
{
    public class CreateUserNotCommandRequest : IRequest<SingleResponse<CreateUserNotCommandResponse>>
    {
        public long Id { get; set; }
        public long UserId { get; set; } = 0;
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public int Ay { get; set; }
        public System.DateTime? Tarih { get; set; }
        public System.DateTime? SonTarih { get; set; }
        public string Etiket { get; set; }
    }
}
