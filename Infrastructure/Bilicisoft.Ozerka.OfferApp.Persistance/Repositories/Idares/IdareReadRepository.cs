using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Idares;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Idares
{
    public class IdareReadRepository : ReadRepository<Idare>, IIdareReadRepository
    {
        public IdareReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
