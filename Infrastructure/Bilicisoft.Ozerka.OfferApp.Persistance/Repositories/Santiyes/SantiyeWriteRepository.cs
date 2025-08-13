using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Santiyes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Santiyes
{
    public class SantiyeWriteRepository : WriteRepository<Santiye>, ISantiyeWriteRepository
    {
        public SantiyeWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
