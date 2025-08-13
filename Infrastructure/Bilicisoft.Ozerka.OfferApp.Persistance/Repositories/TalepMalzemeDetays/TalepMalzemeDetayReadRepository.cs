using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemeDetays;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepMalzemeDetays
{
    public class TalepMalzemeDetayReadRepository : ReadRepository<TalepMalzemeDetay>, ITalepMalzemeDetayReadRepository
    {
        public TalepMalzemeDetayReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
