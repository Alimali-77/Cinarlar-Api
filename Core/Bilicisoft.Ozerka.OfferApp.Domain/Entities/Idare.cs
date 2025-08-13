using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Idare : BaseEntity
    {
        public string Ad { get; set; }
        public ICollection<SantiyeIdare> SantiyeIdares { get; set; }
    }
}
