using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.ParaBirims
{
    public class ParaBirimListVM
    {
        public string EnumParaBirimAd { get; set; }
        public string Tarih { get; set; }
        public double Deger { get; set; }
        public EnumParaBirim EnumParaBirim { get; set; }
    }
}
