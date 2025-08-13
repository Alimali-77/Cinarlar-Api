using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepGiders;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepGiders
{
    public class TalepGiderReadRepository : ReadRepository<TalepGider>, ITalepGiderReadRepository
    {
        public TalepGiderReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
