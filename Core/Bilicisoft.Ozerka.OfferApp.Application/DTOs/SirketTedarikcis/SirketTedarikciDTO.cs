// File: Bilicisoft.Ozerka.OfferApp.Application/DTOs/SirketTedarikcis/SirketTedarikciDTOs.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.SirketTedarikcis
{
    // For creating a new association
    public class SirketTedarikciCreateModel
    {
        public long SirketId { get; set; }
        public long TedarikciId { get; set; }
        public string? Notes { get; set; }
        public bool IsPrimary { get; set; } = false;
    }

    // For updating an existing association
    public class SirketTedarikciUpdateModel
    {
        public long Id { get; set; }
        public long SirketId { get; set; }
        public long TedarikciId { get; set; }
        public string? Notes { get; set; }
        public bool IsPrimary { get; set; }
    }

    // For listing associations
    public class SirketTedarikciListVM
    {
        public long Id { get; set; }
        public long SirketId { get; set; }
        public string SirketAd { get; set; }
        public long TedarikciId { get; set; }
        public string TedarikciAd { get; set; }
        public string? Notes { get; set; }
        public bool IsPrimary { get; set; }
        public DateTime? EklemeTarih { get; set; }
        public DateTime? GuncellemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }
}
