using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumTalepTip:byte
    {
        // Hizmet ve Talep
        [Display(Name = "HZM")]
        HZM = 1,
        [Display(Name = "TLP")]
        TLP = 2
    }
}
