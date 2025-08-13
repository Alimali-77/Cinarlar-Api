using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumKDVDurumu : byte
    {
        [Display(Name = "KDV Dahil")]
        KDVDahil = 0,

        [Display(Name = "KDV Hariç")]
        KDVHaric = 1,

        [Display(Name = "KDV Muaf")]
        KDVMuaf = 2
    }
}