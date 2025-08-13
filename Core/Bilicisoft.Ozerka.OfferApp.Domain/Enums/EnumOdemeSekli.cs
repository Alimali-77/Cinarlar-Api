using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumOdemeSekli : byte
    {
        [Display(Name = "Nakit")]
        Nakit = 0,
        [Display(Name = "Çek")]
        Cek = 1,
        [Display(Name = "Senet")]
        Senet = 2,
        [Display(Name = "Havale")]
        Havale = 3,
        [Display(Name = "Kredi Kartı")]
        KrediKart = 4,
        [Display(Name = "Banka Kartı")]
        BankaKart = 5,
        [Display(Name = "EFT")]
        EFT = 6,
        [Display(Name = "Dijital Cüzdan")]
        DijitalCuzdan = 7
    }
}