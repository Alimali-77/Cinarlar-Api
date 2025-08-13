using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TalepDetay : BaseEntity
    {
        public long TalepId { get; set; }
        public EnumTalepDurum EnumTalepDurum { get; set; }
        public string Aciklama { get; set; }
        public Talep Talep { get; set; }
    }
}
