// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Commands\CreatePozMetraj\CreatePozMetrajCommandRequest.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.CreatePozMetraj
{
    public class CreatePozMetrajCommandRequest : IRequest<CreatePozMetrajCommandResponse>
    {
        // NEW: PozMetraj type
        public EnumPozMetrajTuru EnumPozMetrajTuru { get; set; } = EnumPozMetrajTuru.YaklasikMaliyet;

        // UPDATED: Made nullable
        public long? YaklasikMaliyetId { get; set; }

        // NEW: AltYukleniciSozlesme support
        public long? AltYukleniciSozlesmeId { get; set; }

        public long? PozId { get; set; }
        public long? IsGrubuId { get; set; }
        public string PozNo { get; set; } = "";
        public string ImalatinCinsi { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public decimal Miktar { get; set; }
        public decimal BirimFiyat { get; set; }
        public bool IsElleGiris { get; set; }
        public string Mahal { get; set; } = "";

        // Teknik Ofis fields
        public decimal? IscilikNakliyeMontaj { get; set; }
        public decimal? Malzeme { get; set; }
    }
}