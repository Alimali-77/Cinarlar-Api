using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Malzemes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Malzemes;

public class MalzemeReadRepository : ReadRepository<Malzeme>, IMalzemeReadRepository
{
    public MalzemeReadRepository(BilicisoftSPKDbContext context) : base(context) { }
}
