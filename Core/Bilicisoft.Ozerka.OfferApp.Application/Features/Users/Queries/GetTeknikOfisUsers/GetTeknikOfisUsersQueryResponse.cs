namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Users.Queries.GetTeknikOfisUsers
{
    public class GetTeknikOfisUsersQueryResponse
    {
        public long Id { get; set; }
        public string AdSoyad { get; set; }
        public string Role { get; set; }
        public string? Unvan { get; set; }
        public string Email { get; set; }
        public string PhoneNumber { get; set; }
    }
}