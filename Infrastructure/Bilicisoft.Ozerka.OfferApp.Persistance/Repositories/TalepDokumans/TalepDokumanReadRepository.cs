using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepDokumans;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepDokumans
{
    public class TalepDokumanReadRepository : ReadRepository<TalepDokuman>, ITalepDokumanReadRepository
    {
        public TalepDokumanReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}

