// src\Core\Bilicisoft.Ozerka.OfferApp.Application\Features\PozMetrajs\Commands\UpdatePozMetraj\UpdatePozMetrajCommandRequest.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using MediatR;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozMetrajs.Commands.UpdatePozMetraj
{
    public class UpdatePozMetrajCommandRequest : IRequest<UpdatePozMetrajCommandResponse>
    {
        public long Id { get; set; }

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
        public decimal? SecilenFiyat { get; set; }
        public string Mahal { get; set; } = "";

        // Existing Satinalma fields
        public decimal? SatinalmaIscilik { get; set; }
        public decimal? SatinalmaNakliye { get; set; }
        public decimal? SatinalmaMontaj { get; set; }
        public decimal? SatinalmaToplamFiyat { get; set; }

        // Teknik Ofis fields
        public decimal? IscilikNakliyeMontaj { get; set; }
        public decimal? Malzeme { get; set; }
    }
}