using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepDetays
{
    public class TalepDetayListVM
    {
        public string AdSoyad { get; set; }
        public string Aciklama { get; set; }
        public DateTime Tarih { get; set; }
        public EnumTalepDurum EnumTalepDurum { get; set; }
    }

    public class TalepDetayBildirimListVM
    {
        public long? UstTalepId { get; set; }
        public bool IsTeklif { get; set; }
        public long TalepId { get; set; }
        public string AdSoyad { get; set; }
        public string Aciklama { get; set; }
        public DateTime Tarih { get; set; }
        public EnumTalepDurum EnumTalepDurum { get; set; }
    }
}
