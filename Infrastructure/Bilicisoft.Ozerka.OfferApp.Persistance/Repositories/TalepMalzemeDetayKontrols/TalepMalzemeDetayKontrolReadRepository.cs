using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemeDetayKontrols;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepMalzemeDetayKontrols
{
    public class TalepMalzemeDetayKontrolReadRepository : ReadRepository<TalepMalzemeDetayKontrol>, ITalepMalzemeDetayKontrolReadRepository
    {
        public TalepMalzemeDetayKontrolReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
