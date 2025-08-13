using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumTalepDurum : byte
    {
        [Display(Name = "Taslak kaydedildi.")]
        Taslak = 0,
        [Display(Name = "Talep yapıldı.")]
        Talep = 1,
        [Display(Name = "Talep uzmana atandı.")]
        TalepAtama = 2,
        [Display(Name = "Talep onaylandı, teklif toplanıyor.")] // Teklifler bekleniyor.
        TalepOnay = 3,
        [Display(Name = "Talep kapatıldı.")] // S.müdürü talebi kapattı.
        TalepRed = 4,
        [Display(Name = "Satın alma müdürüne iletildi.")] // Satış Müdürü iletilmesi işlemi
        TalepSatisMudur = 5,
        [Display(Name = "Üst yöneticiye iletildi.")] // Genel Müdürü iletilmesi işlemi
        TalepSatisUstYonetici = 6,
        [Display(Name = "Satın alma müdür onayını bekliyor.")] // Genel Müdürü ONAY işlemi
        TalepSatisMudurOnay = 7,
        [Display(Name = "Satın alma uzman onayını bekliyor.")] // Satış Personeli ONAY işlemi
        TalepSatisPersonelOnay = 8,
        [Display(Name = "Teklif onaylandı, teslimat bekleniyor.")] // Sipariş bekleniyor.
        TalepTeklifSiparis = 9,
        [Display(Name = "Teklif üst yönetici tarafından red edildi.")] // Sipariş bekleniyor.
        TalepTeklifUstYoneticiRed = 10,
        [Display(Name = "Teklif satın alma müdür tarafından red edildi.")] // Sipariş bekleniyor.
        TalepTeklifMudurRed = 11,
        [Display(Name = "Talep süreçleri tamamlandı.")]
        TalepTamamlandi = 12,
    }
}
