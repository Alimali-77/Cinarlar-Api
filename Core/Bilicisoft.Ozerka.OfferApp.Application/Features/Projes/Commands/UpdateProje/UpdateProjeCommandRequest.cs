using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Projes.Commands.UpdateProje
{
    public class UpdateProjeCommandRequest : IRequest<UpdateProjeCommandResponse>
    {
        public long Id { get; set; }
        public string ProjeKod { get; set; }
        public string ProjeAdi { get; set; }
        public string KisaAd { get; set; } = "";
        public DateTime? SonTarih { get; set; }
        public string Notlar { get; set; }
        public long MusteriId { get; set; }
        public long SirketId { get; set; }
        // Removed SantiyeId completely
    }
}