using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Depos;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Depos
{
    public class DepoWriteRepository : WriteRepository<Depo>, IDepoWriteRepository
    {
        public DepoWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
