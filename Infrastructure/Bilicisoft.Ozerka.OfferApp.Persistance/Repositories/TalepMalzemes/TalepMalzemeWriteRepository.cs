using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepMalzemes
{
    public class TalepMalzemeWriteRepository : WriteRepository<TalepMalzeme>, ITalepMalzemeWriteRepository
    {
        public TalepMalzemeWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
