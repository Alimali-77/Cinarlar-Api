using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumAuthorityModule : byte
    {
        [Display(Name = "Anasayfa")]
        Dashboard = 0,
        [Display(Name = "X")]
        X = 1,
        [Display(Name = "Teklif")]
        Offer = 2,
        [Display(Name = "Sipariş")]
        Order = 3
    }
}
