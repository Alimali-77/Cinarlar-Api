using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Depos;
using Bilicisoft.Ozerka.OfferApp.Application.DTOs.Sirkets;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Depos.Queries.GetDepoById
{
    public class GetDepoByIdQueryResponse : DepoUpdateModel
    {
        public List<SirketListDropdownVM> SirketsDropdown { get; set; }
    }
}
