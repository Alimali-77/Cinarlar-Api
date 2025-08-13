using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Sirkets;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Sirkets
{
    public class SirketWriteRepository : WriteRepository<Sirket>, ISirketWriteRepository
    {
        public SirketWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
