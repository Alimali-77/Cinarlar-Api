using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Commands.UpdateYaklasikMaliyet
{
    public class UpdateYaklasikMaliyetCommandRequest : IRequest<UpdateYaklasikMaliyetCommandResponse>
    {
        public long Id { get; set; }
        public long ProjeId { get; set; }
        public string Ad { get; set; }
        public string Aciklama { get; set; }
        public decimal MuteahhitKarOrani { get; set; }
    }
}