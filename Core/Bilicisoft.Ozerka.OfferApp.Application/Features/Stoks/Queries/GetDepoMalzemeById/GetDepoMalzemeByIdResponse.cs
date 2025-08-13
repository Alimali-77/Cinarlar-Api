using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Stoks.Queries.GetDepoMalzemeById
{
    public class GetDepoMalzemeByIdResponse
    {
        public DateTime EklemeTarih { get; set; }
        public string Aciklama { get; set; }
        public EnumStokTur EnumStokTur { get; set; }
    }
}
