
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class IhaleDokuman : BaseEntity
    {
        public long IhaleId { get; set; }
        public long DokumanId { get; set; }
        public EnumIhaleDokumanTuru EnumIhaleDokumanTuru { get; set; }

        // Navigation properties
        public Ihale Ihale { get; set; }
        public Dokuman Dokuman { get; set; }
    }
}
