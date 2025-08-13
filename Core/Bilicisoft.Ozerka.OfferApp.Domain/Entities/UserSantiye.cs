using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class UserSantiye : BaseEntity
    {
        public long UserId { get; set; }
        public long SantiyeId { get; set; }
        public User User { get; set; }
        public Santiye Santiye { get; set; }
    }
}
