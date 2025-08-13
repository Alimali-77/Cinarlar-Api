using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.YaklasikMaliyets.Commands.CreateYaklasikMaliyet
{
    public class CreateYaklasikMaliyetCommandRequest : IRequest<CreateYaklasikMaliyetCommandResponse>
    {
        public long ProjeId { get; set; }
        public string Ad { get; set; }
        public string Aciklama { get; set; }
        public decimal MuteahhitKarOrani { get; set; } = 25.0M;
    }
}