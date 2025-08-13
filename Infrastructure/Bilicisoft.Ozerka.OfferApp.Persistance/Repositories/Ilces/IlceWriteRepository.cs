using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Ilces;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Ilces
{
    public class IlceWriteRepository : WriteRepository<Ilce>, IIlceWriteRepository
    {
        public IlceWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}