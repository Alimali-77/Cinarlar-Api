using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.CreateProje
{
    public class CreateProjeCommandRequest : IRequest<CreateProjeCommandResponse>
    {
        public string ProjeKod { get; set; }
        public string ProjeAdi { get; set; }
        public string KisaAd { get; set; } = "";
        public DateTime? SonTarih { get; set; }
        public string Notlar { get; set; }
        public long MusteriId { get; set; }
        public long SirketId { get; set; }
        // Removed SantiyeId completely - will default to null in entity
    }
}