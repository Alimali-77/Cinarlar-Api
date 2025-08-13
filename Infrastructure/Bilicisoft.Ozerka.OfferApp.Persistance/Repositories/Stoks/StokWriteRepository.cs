using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Stoks;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Stoks
{
    public class StokWriteRepository : WriteRepository<DepoMalzemeStok>, IStokWriteRepository
    {
        public StokWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
