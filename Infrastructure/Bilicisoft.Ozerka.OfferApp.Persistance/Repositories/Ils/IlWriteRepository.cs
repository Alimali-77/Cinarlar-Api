using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Ils;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Ils
{
    public class IlWriteRepository : WriteRepository<Il>, IIlWriteRepository
    {
        public IlWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}