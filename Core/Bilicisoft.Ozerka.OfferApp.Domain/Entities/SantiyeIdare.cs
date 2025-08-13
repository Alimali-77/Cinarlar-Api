using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class SantiyeIdare: BaseEntity
    {
        public long SantiyeId { get; set; }
        public long IdareId { get; set; }
        public Santiye Santiye { get; set; }
        public Idare Idare { get; set; }
    }
}
