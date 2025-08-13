namespace Bilicisoft.Ozerka.OfferApp.Application.Features.PozKitabis.Queries.GetPozKitabis
{
    public class GetPozKitabisQueryResponse
    {
        public long Id { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public int Yil { get; set; }
        public System.DateTime GecerlilikTarihi { get; set; }
    }
}