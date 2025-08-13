using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class MusteriYetkiliKisi : BaseEntity
    {
        public long MusteriId { get; set; }
        public string Ad { get; set; }
        public string Soyad { get; set; }
        public string Unvan { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Notlar { get; set; } = "";
        public bool IsAktif { get; set; } = true;

        // Navigation property
        public Musteri Musteri { get; set; }
    }
}
