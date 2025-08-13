using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.PozMetrajs
{
    public class PozMetrajWriteRepository : WriteRepository<PozMetraj>, IPozMetrajWriteRepository
    {
        public PozMetrajWriteRepository(BilicisoftSPKDbContext context) : base(context) { }

    }
}