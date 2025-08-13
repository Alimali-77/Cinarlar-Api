using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Depos;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Depos
{
    public class DepoReadRepository : ReadRepository<Depo>, IDepoReadRepository
    {
        public DepoReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
