using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class PozKitabi : BaseEntity
    {
        public string Ad { get; set; } // CSB, DSİ, İLB, DLH, etc.
        public string Kod { get; set; }
        public int Yil { get; set; }
        public DateTime GecerlilikTarihi { get; set; }

        // Navigation properties
        public ICollection<Poz> Pozs { get; set; }
    }
}
