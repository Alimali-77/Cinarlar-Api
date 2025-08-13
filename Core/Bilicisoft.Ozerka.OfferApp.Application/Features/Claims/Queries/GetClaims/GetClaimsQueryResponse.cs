using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Application.Features.Claims.Queries.GetClaims
{
    public class GetClaimsQueryResponse
    {
        public int Id { get; set; }
        public string Name { get; set; }
        public string Description { get; set; }
        public string ClaimValue { get; set; }
        public bool IsShow { get; set; }
        public EnumAuthorityModule EnumAuthorityModule { get; set; }
        //public string? EnumAuthorityModuleText
        //{
        //    get
        //    {
        //        return this.EnumAuthorityModuleText;
        //    }
        //    set 
        //    {
        //        this.EnumAuthorityModuleText = Enum.GetName<EnumAuthorityModule>(this.EnumAuthorityModule);
        //    }
        //}
    }
}
