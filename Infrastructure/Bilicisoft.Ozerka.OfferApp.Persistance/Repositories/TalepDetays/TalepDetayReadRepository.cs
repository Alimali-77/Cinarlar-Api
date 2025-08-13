using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepDetays;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepDetays
{
    public class TalepDetayReadRepository : ReadRepository<TalepDetay>, ITalepDetayReadRepository
    {
        public TalepDetayReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
