using System;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class YaklasikMaliyet : BaseEntity
    {
        public long ProjeId { get; set; }
        public string Ad { get; set; }
        public string Aciklama { get; set; } = "";
        public decimal ToplamMaliyet { get; set; }
        public decimal MuteahhitKarOrani { get; set; } = 25.0M; // Default 25%
        public decimal MuteahhitKarTutari { get; set; }
        public decimal GenelToplam { get; set; }
        public bool IsAktif { get; set; } = true;

        // Navigation properties
        public Proje Proje { get; set; }
        public ICollection<PozMetraj> PozMetrajs { get; set; } = new List<PozMetraj>();
        public ICollection<DigerGider> DigerGiders { get; set; } = new List<DigerGider>();
    }
}