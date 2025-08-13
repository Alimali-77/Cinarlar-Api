namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs
{
    public class Token
    {
        public string RefreshToken { get; set; }
        public string AccessToken { get; set; }
        public DateTime Expiration { get; set; }
        public UserTokenDTO User { get; set; }
    }

    public class UserTokenDTO
    {
        public long Id { get; set; }
        public string RoleName { get; set; }
        public string Email { get; set; }
        public string NameSurname { get; set; }
        public bool IsGm { get; set; }
        public bool IsUstYonetici { get; set; }
        public bool IsDepoSorumlu { get; set; }
        public bool IsKullanici { get; set; }
        public bool IsSantiyeSef { get; set; }
        public bool IsUzman { get; set; }
        public bool IsSistemAnalist { get; set; }
        public bool IsFinans { get; set; }
        public bool IsMuhasebe { get; set; }
        public bool IsHukuk { get; set; }
        public bool IsAdmin { get; set; }
        public bool IsTeknikOfisUzmani { get; set; }
        public bool IsTeknikOfisMuduru { get; set; }
        public List<int>? Claims { get; set; }
    }
}