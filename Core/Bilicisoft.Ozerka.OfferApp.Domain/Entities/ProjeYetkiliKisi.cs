using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class ProjeYetkiliKisi : BaseEntity
    {
        public long ProjeId { get; set; }
        public long UserId { get; set; }
        public EnumProjeRolu EnumProjeRolu { get; set; }
        public string OzelNot { get; set; } = "";

        // Navigation properties
        public Proje Proje { get; set; }
        public User User { get; set; }
    }
}
