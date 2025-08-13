namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepDokumans
{
    public class TalepDokumanByTalepListDTO
    {
        public long Id { get; set; }
        public string Ad { get; set; }
        public DateTime Tarih { get; set; }
        public string Path { get; set; }
        public string Yukleyen { get; set; }
        public long YukleyenId { get; set; }
    }
}
