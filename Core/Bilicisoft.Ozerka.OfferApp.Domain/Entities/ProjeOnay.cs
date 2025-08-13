using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class ProjeOnay : BaseEntity
    {
        public long ProjeId { get; set; }
        public long OnaylayanId { get; set; }
        public EnumProjeOnayDurumu EnumProjeOnayDurumu { get; set; }
        public DateTime OnayTarihi { get; set; }
        public string OnayAciklamasi { get; set; } = "";
        public EnumProjeOnayTuru EnumProjeOnayTuru { get; set; }

        // Navigation properties
        public Proje Proje { get; set; }
        public User Onaylayan { get; set; }
    }
}
