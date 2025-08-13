using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ilces
{
    public class IlceCreateModel
    {
        public string IlceName { get; set; }
        public long SehirId { get; set; }
    }

    public class IlceUpdateModel : IlceCreateModel
    {
        public long Id { get; set; }
    }

    public class IlceListVM
    {
        public long Id { get; set; }
        public string IlceName { get; set; }
        public long SehirId { get; set; }
        public string SehirName { get; set; }
        public DateTime EklemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }

    public class IlceDropdownVM
    {
        public long Id { get; set; }
        public string IlceName { get; set; }
        public long SehirId { get; set; }
    }
}