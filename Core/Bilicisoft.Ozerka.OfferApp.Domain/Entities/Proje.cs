using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;
using System.ComponentModel.DataAnnotations.Schema;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class Proje : BaseEntity
    {
        public string ProjeKod { get; set; } = "";
        public string ProjeAdi { get; set; } = "";
        public string KisaAd { get; set; } = "";
        public DateTime? SonTarih { get; set; }
        public string Notlar { get; set; } = "";
        public EnumProjeDurum EnumProjeDurum { get; set; } = EnumProjeDurum.Taslak;
        public long MusteriId { get; set; }
        public long SirketId { get; set; }
        public long? SantiyeId { get; set; } // Nullable for backward compatibility

        // Navigation properties
        public Musteri Musteri { get; set; }
        public Sirket Sirket { get; set; }
        public Santiye? Santiye { get; set; } // Nullable navigation property
        public ICollection<ProjeOnay> ProjeOnays { get; set; } = new List<ProjeOnay>();
        public ICollection<Ihale> Ihales { get; set; } = new List<Ihale>();
        public ICollection<ProjeDokuman> ProjeDokumans { get; set; } = new List<ProjeDokuman>();
        public ICollection<ProjeYetkiliKisi> ProjeYetkiliKisis { get; set; } = new List<ProjeYetkiliKisi>();
        public ICollection<YaklasikMaliyet> YaklasikMaliyets { get; set; } = new List<YaklasikMaliyet>();
        public ICollection<Sozlesme> Sozlesmes { get; set; } = new List<Sozlesme>();
        public ICollection<IsGrubu> IsGrublari { get; set; } = new List<IsGrubu>();
    }
}