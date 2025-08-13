using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class DepoMalzemeStokDetay : BaseEntity
    {
        public long DepoMalzemeStokId { get; set; }
        public string Aciklama { get; set; }
        public EnumStokTur EnumStokTur { get; set; }
        public DepoMalzemeStok DepoMalzemeStok { get; set; }
    }
}
