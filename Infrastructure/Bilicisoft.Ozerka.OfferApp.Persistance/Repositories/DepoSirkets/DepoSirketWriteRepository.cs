using Bilicisoft.Ozerka.OfferApp.Application.Repositories.DepoSirkets;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.DepoSirkets
{
    public class DepoSirketWriteRepository : WriteRepository<DepoSirket>, IDepoSirketWriteRepository
    {
        public DepoSirketWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
