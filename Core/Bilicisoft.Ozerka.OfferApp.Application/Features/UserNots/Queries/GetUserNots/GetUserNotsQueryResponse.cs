namespace Bilicisoft.Ozerka.OfferApp.Application.Features.UserNots.Queries.GetUserNots
{
    public class GetUserNotsQueryResponse
    {
        public long Id { get; set; }
        public long UserId { get; set; }
        public string Baslik { get; set; }
        public string Aciklama { get; set; }
        public int Ay { get; set; }
        public System.DateTime? Tarih { get; set; }
        public System.DateTime? SonTarih { get; set; }
        public string Etiket { get; set; }
    }
}
