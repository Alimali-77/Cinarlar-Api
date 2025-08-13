using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TalepTedarikci : BaseEntity
    {
        public long TalepId { get; set; }
        public long TedarikciId { get; set; }
        public string TalepGuid { get; set; }
        public string TedarikciGuid { get; set; }
        public Talep Talep { get; set; }
        public Tedarikci Tedarikci { get; set; }
    }
}
