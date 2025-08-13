using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TalepNot : BaseEntity
    {
        public long TalepId { get; set; }
        public string Aciklama { get; set; }
        public Talep Talep { get; set; }
    }
}
