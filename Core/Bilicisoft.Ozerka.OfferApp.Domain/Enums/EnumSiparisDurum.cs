using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumSiparisDurum : byte
    {
        [Display(Name = "İrsaliye girişi yapılıyor.")]
        Giris = 1,
        //[Display(Name = "Depo sorumlusu onayını bekliyor.")]
        //DepoOnayBekliyor = 6,
        [Display(Name = "Yetkili onayı bekliyor.")]
        YetkiliOnayBekliyor = 2,
        [Display(Name = "Santiye şefi onayını bekliyor.")]
        SantiyeSefOnayBekliyor = 3,
        [Display(Name = "Onay verildi, fatura girişi bekleniyor.")]
        FaturaBekleniyor = 4,
        [Display(Name = "Satın alma müdür onayını bekliyor.")]
        OnayBekleniyor = 5,
        [Display(Name = "Finans birimi onayını bekliyor.")]
        FinansBekliyor = 6,
        [Display(Name = "Ödeme listesine alındı.")]
        OdemeListesi = 7,
        [Display(Name = "Ödeme yapıldı.")]
        OdemeTamamlandi = 10,
        [Display(Name = "İptal edildi.")]
        Iptal = 8,
        [Display(Name = "Tekrar fatura giriş bekleniyor.")]
        FaturaTekrarBekleniyor = 9
    }
}
