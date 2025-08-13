using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.TalepMalzemes
{
    public class TalepMalzemeCreateModel
    {
        public long TalepId { get; set; }
        public long MalzemeId { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string Aciklama { get; set; }
        public double Miktar { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public EnumMalzemeDurum EnumMalzemeDurum { get; set; } = EnumMalzemeDurum.Bekliyor;
    }

    public class TalepMalzemeUpdateModel
    {
        public long TalepId { get; set; }
        public long MalzemeId { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string Aciklama { get; set; }
        public double Miktar { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public EnumMalzemeDurum EnumMalzemeDurum { get; set; } = EnumMalzemeDurum.Bekliyor;
    }

    public class TalepMalzemeSingleVM
    {
        public long Id { get; set; }
        public long TalepId { get; set; }
        public long MalzemeId { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string Aciklama { get; set; }
        public double Miktar { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public EnumMalzemeDurum EnumMalzemeDurum { get; set; }
        public bool IsSave { get; set; } = true;
    }

    public class TalepMalzemeListVM
    {
        public long Id { get; set; }
        public long TalepId { get; set; }
        public long MalzemeId { get; set; }
        public string Ad { get; set; }
        public string Kod { get; set; }
        public string Aciklama { get; set; }
        public double Miktar { get; set; }
        public EnumBirim EnumBirim { get; set; }
        public EnumMalzemeDurum EnumMalzemeDurum { get; set; }
        public long? UserId { get; set; }
        public string? PersonelAdSoyad { get; set; }
        public string EnumMalzemeDurumAd { get { return BaseEnum.GetEnumMalzemeDurumName(EnumMalzemeDurum); } }
    }
}
