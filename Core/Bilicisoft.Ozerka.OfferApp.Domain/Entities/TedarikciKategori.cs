using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities
{
    public class TedarikciKategori : BaseEntity
    {
        public long TedarikciId { get; set; }
        public long KategoriId { get; set; }
        public bool IsUstKategori { get; set; }
        public Tedarikci Tedarikci { get; set; }
        public Kategori Kategori { get; set; }
    }
}
