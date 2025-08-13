using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Claims;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Claims;

public class ClaimWriteRepository : WriteRepository<Claim>, IClaimWriteRepository
{
    public ClaimWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
}
