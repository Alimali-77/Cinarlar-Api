using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Poz : BaseEntity
    {
        public long PozKitabiId { get; set; }
        public long? IsGrubuId { get; set; }
        public string PozNo { get; set; } = "";
        public string Tanimi { get; set; } = "";
        public EnumBirim EnumBirim { get; set; }
        public decimal BirimFiyat { get; set; }
        public DateTime BirimFiyatTarihi { get; set; }

        // Navigation properties
        public PozKitabi PozKitabi { get; set; }
        public IsGrubu IsGrubu { get; set; }
        public ICollection<PozMetraj> PozMetrajs { get; set; } = new List<PozMetraj>();
    }
}