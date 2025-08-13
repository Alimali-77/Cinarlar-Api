namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.TedarikciSubes
{
    public class TedarikciSubeListVM
    {
        public long Id { get; set; }
        public long TedarikciId { get; set; }
        public string Ad { get; set; }
        public string Ulke { get; set; }
        public string Sehir { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string? Faks { get; set; }
    }
    public class TedarikciSubeCreateModel
    {
        public long Id { get; set; } = 0;
        public long TedarikciId { get; set; }
        public string Ad { get; set; }
        public string Ulke { get; set; }
        public string Sehir { get; set; }
        public string Adres { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string? Faks { get; set; }
    }
}
