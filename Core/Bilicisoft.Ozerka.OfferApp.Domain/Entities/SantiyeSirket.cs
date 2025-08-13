using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class SantiyeSirket : BaseEntity
    {
        public long SirketId { get; set; }
        public long SantiyeId { get; set; }
        public Santiye Santiye { get; set; }
        public Sirket Sirket { get; set; }
    }
}
