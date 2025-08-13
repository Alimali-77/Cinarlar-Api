using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemeDetayKontrols
{
    public class TalepMalzemeDetayKontrolListDTO
    {
        public EnumTalepMalzemeDetayDurum EnumTalepMalzemeDetayDurum { get; set; }
        public string TalepMalzemeDetayDurumAd { get; set; }
        //public string TalepMalzemeDetayDurumAd { get { return BaseEnum.GetEnumTalepMalzemeDetayDurumName(EnumTalepMalzemeDetayDurum); } }
        public long Id { get; set; }
        public string Ad { get; set; }
        public double Miktar { get; set; }
        public double Kalan { get; set; }
        public string MalzemeBirimAd { get; set; }
        //public string TalepMalzemeDetayDurumAd { get; set; }
        public double BirimFiyat { get; set; }
        //public double BirimFiyatDoviz { get; set; }
        public string EnumParaBirimAd { get; set; }
        public DateTime Tarih { get; set; }
    }

    public class TalepMalzemeDetayStokKontrolListDTO
    {
        public long Id { get; set; }
        public long MalzemeId { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public string Ad { get; set; }
        public double Miktar { get; set; }
    }
}
