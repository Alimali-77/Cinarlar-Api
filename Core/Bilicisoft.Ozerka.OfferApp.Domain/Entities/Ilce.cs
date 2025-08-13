using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Ilce : BaseEntity
    {
        public string IlceName { get; set; }
        public long SehirId { get; set; }

        // Navigation property
        public Il Sehir { get; set; }
        public ICollection<Musteri> Musteris { get; set; }
    }
}