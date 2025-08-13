using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Musteris.Commands.UpdateMusteri
{
    public class UpdateMusteriCommandRequest : IRequest<UpdateMusteriCommandResponse>
    {
        public long Id { get; set; }
        public EnumMusteriTur EnumMusteriTur { get; set; }
        public bool IsTuzel { get; set; }
        public string? Unvan { get; set; }
        public string? KisaAd { get; set; }
        public string? VergiTCNo { get; set; }
        public string? VergiDairesi { get; set; }
        public string? WebAdres { get; set; }
        public string? Telefon { get; set; }
        public string? Email { get; set; }
        public string? Ulke { get; set; }

        // For Turkey - use IDs
        public long? IlId { get; set; }
        public long? IlceId { get; set; }

        // For other countries - use strings
        public string? Il { get; set; }
        public string? Ilce { get; set; }

        public string? Adres { get; set; }
        public bool IsEpostaGonderim { get; set; }
        public bool IsSmsGonderim { get; set; }
        public string? GSMSirketi { get; set; }
    }
}