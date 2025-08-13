using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities;

public class Kategori : BaseEntity
{
    public long? UstKategoriId { get; set; }
    public string Ad { get; set; }
    public string? Aciklama { get; set; }
    public bool IsUstKategori { get; set; } = false;
    public Kategori? Kategori1 { get; set; }
    public ICollection<Kategori>? Kategoris { get; set; }
    public ICollection<Malzeme>? Malzemes { get; set; }
    //public ICollection<DepoMalzemeStok> DepoMalzemeStoks { get; set; }
    public ICollection<TedarikciKategori> TedarikciKategoris { get; set; }
}
