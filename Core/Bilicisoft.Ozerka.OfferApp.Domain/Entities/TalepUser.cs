using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TalepUser : BaseEntity
    {
        public long TalepId { get; set; }
        public long UserId { get; set; }
        public Talep Talep { get; set; }
        public User User { get; set; }
    }
}
