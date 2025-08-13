using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SirketTedarikcis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories
{
    public class SirketTedarikciReadRepository : ReadRepository<SirketTedarikci>, ISirketTedarikciReadRepository
    {
        public SirketTedarikciReadRepository(BilicisoftSPKDbContext context) : base(context)
        {
        }
    }
}
