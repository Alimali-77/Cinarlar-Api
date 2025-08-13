namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Depos
{
    public class DepoCreateModel
    {
        public long UserId { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adres { get; set; }
        public string Aciklama { get; set; }
        public List<long> Sirkets { get; set; }
    }

    public class DepoUpdateModel
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string Telefon { get; set; }
        public string Email { get; set; }
        public string Adres { get; set; }
        public string Aciklama { get; set; }
        public List<long> Sirkets { get; set; }
    }

    public class DepoDropdownVM
    {
        public long Id { get; set; }
        public string Ad { get; set; }
    }
}
