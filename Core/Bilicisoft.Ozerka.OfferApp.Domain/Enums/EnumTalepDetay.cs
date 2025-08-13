using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumTalepDetay : byte
    {
        [Display(Name = "Talep oluşturuldu.")]
        TalepCreated = 1,
        [Display(Name = "Talep güncellendi.")]
        TalepUpdated = 2,
        [Display(Name = "Talep yapıldı.")]
        TalepDone = 3,
        [Display(Name = "Talep teklif oluşturuldu.")]
        TalepTeklifCreated = 4,
        [Display(Name = "Talep atama işlemi yapıldı.")]
        TalepAssign = 5,
        [Display(Name = "Talep Teklif bilgileri güncelleme işlemi yapıldı.")]
        TalepTeklifUpdated = 6,
        [Display(Name = "Tedarikçilere e-mail gönderildi.")]
        TalepTeklifSend = 7,
        [Display(Name = "Satış müdürüne iletildi.")]
        TalepTeklifCheckSatisMudur = 8,
        [Display(Name = "Teklif onaylandı, sipariş bekleniyor.")]
        TalepTeklifOnay = 9
    }
}
