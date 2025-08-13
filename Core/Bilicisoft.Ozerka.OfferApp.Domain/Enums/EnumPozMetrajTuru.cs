// src\Core\Bilicisoft.Ozerka.OfferApp.Domain\Enums\EnumPozMetrajTuru.cs
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumPozMetrajTuru
    {
        [Display(Name = "Yaklaşık Maliyet")]
        YaklasikMaliyet = 1,

        [Display(Name = "Alt Yüklenici Sözleşmesi")]
        AltYukleniciSozlesme = 2
    }
}