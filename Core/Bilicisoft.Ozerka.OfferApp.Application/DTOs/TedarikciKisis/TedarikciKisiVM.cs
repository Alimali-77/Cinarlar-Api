namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.TedarikciKisis
{
    public class TedarikciKisiListVM
    {
        public long Id { get; set; }
        public long TedarikciId { get; set; }
        public long TedarikciSubeId { get; set; }
        public string TedarikciSubeAd { get; set; }
        public string AdSoyad { get; set; }
        public string Gorev { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
    }

    public class TedarikciKisiCreateModel
    {
        public long Id { get; set; } = 0;
        public long TedarikciId { get; set; }
        public long TedarikciSubeId { get; set; }
        public string AdSoyad { get; set; }
        public string Gorev { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
    }
}
