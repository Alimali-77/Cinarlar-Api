using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Pozs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Pozs
{
    public class PozWriteRepository : WriteRepository<Poz>, IPozWriteRepository
    {
        public PozWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}