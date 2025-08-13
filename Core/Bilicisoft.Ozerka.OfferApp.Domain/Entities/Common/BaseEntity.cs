using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common
{
    public class BaseEntity
    {
        [Key]
        public long Id { get; set; }
        public DateTime EklemeTarih { get; set; } = DateTime.Now;
        public DateTime? GuncellemeTarih { get; set; }
        public long? EkleyenId { get; set; }
        public long? GuncelleyenId { get; set; }
        public CommonStatus Durum { get; set; }
    }
}
