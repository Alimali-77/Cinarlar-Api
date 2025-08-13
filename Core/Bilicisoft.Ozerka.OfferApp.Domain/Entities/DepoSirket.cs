using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class DepoSirket: BaseEntity
    {
        public long DepoId { get; set; }
        public long SirketId { get; set; }
        public Depo Depo { get; set; }
        public Sirket Sirket { get; set; }
    }
}
