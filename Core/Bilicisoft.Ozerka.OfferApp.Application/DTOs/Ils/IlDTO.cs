using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.DTOs.Ils
{
    public class IlCreateModel
    {
        public string SehirName { get; set; }
    }

    public class IlUpdateModel : IlCreateModel
    {
        public long Id { get; set; }
    }

    public class IlListVM
    {
        public long Id { get; set; }
        public string SehirName { get; set; }
        public int IlceCount { get; set; }
        public DateTime EklemeTarih { get; set; }
        public CommonStatus Durum { get; set; }
    }

    public class IlDropdownVM
    {
        public long Id { get; set; }
        public string SehirName { get; set; }
    }
}