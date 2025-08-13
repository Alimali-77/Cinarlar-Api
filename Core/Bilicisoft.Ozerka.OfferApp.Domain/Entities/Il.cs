using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Il : BaseEntity
    {
        public string SehirName { get; set; }

        // Navigation properties
        public ICollection<Ilce> Ilces { get; set; }
        public ICollection<Musteri> Musteris { get; set; }
    }
}