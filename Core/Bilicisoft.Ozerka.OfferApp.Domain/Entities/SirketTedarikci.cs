
// File: Bilicisoft.Ozerka.OfferApp.Domain/Entities/SirketTedarikci.cs
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class SirketTedarikci : BaseEntity
    {
        public long SirketId { get; set; }
        public long TedarikciId { get; set; }

        // Navigation properties
        public Sirket Sirket { get; set; }
        public Tedarikci Tedarikci { get; set; }

        // Optional: Additional relationship properties
        public string? Notes { get; set; }
        public bool IsPrimary { get; set; } = false;
    }
}