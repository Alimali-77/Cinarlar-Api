using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumTalepMalzemeDetayDurum : byte
    {
        [Display(Name = "Değerlendiriliyor")]
        Degerlendiriliyor = 1,
        [Display(Name = "Tamamlandı")]
        Tamamlandi = 2,
        [Display(Name = "Eksik")]
        Eksik = 3
    }
}
