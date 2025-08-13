using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SantiyeSirkets;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.SantiyeSirkets
{
    public class SantiyeSirketWriteRepository : WriteRepository<SantiyeSirket>, ISantiyeSirketWriteRepository
    {
        public SantiyeSirketWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
