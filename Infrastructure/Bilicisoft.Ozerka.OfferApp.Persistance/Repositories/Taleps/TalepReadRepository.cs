using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Taleps;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Taleps
{
    public class TalepReadRepository : ReadRepository<Talep>, ITalepReadRepository
    {
        public TalepReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
