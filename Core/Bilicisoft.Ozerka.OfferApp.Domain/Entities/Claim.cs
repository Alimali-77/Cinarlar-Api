using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Domain.Entities;

public class Claim : BaseEntity
{
    public string ClaimValue { get; set; }
    public string Name { get; set; }
    public string Description { get; set; }
    public bool IsShow { get; set; } = false;
    public EnumAuthorityModule EnumAuthorityModule { get; set; }
}
