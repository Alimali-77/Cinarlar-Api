using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SantiyeIdares;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.SantiyeIdares
{
    public class SantiyeIdareWriteRepository : WriteRepository<SantiyeIdare>, ISantiyeIdareWriteRepository
    {
        public SantiyeIdareWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
