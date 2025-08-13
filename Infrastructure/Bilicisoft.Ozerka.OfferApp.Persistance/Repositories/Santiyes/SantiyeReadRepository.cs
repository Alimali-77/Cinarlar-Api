using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Santiyes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Santiyes
{
    public class SantiyeReadRepository : ReadRepository<Santiye>, ISantiyeReadRepository
    {
        public SantiyeReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
