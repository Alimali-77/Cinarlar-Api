namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemeDetayYorums
{
    public class TalepMalzemeDetayYorumListVM
    {
        public string UserName { get; set; }
        public string Aciklama { get; set; }
        public DateTime Tarih { get; set; }
    }

    public class TalepMalzemeDetayYorumControlVM
    {
        public long TalepId { get; set; }
        public string Ad { get; set; }
        public long TalepMalzemeId { get; set; }
        public long Sayi { get; set; }
        public DateTime Tarih { get; set; }
    }
}
