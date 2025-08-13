
using System.ComponentModel.DataAnnotations;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Enums
{
    public enum EnumProjeRolu : byte
    {
        [Display(Name = "Proje Müdürü")]
        ProjeMuduru = 0,

        [Display(Name = "Teknik Ofis Personeli")]
        TeknikOfisPersoneli = 1,

        [Display(Name = "Saha Mühendisi")]
        SahaMuhendisi = 2,

        [Display(Name = "Teknik Ofis Müdürü")]
        TeknikIslerMuduru = 3,

        [Display(Name = "İdari İşler Yetkilisi")]
        IdariIslerYetkilisi = 4
    }
}
