using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepTeklifs
{
    public class TalepTeklifReadRepository : ReadRepository<TalepTeklif>, ITalepTeklifReadRepository
    {
        public TalepTeklifReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
