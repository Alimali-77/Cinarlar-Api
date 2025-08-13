namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.TedarikciDokumans
{
    public class TedarikciDokumanListDTO
    {
        public string TedarikciAd { get; set; }
        public long Id { get; set; }
        public DateTime Tarih { get; set; }
        public string Ad { get; set; }
        public string Path { get; set; }
        public string Etikets { get; set; }
        public string Aciklama { get; set; }
        public bool IsTum { get; set; }
        public string Yukleyen { get; set; }
    }
}
