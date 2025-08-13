using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Pozs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Pozs
{
    public class PozReadRepository : ReadRepository<Poz>, IPozReadRepository
    {
        public PozReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}