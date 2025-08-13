using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciDokumans;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TedarikciDokumans
{
    public class TedarikciDokumanReadRepository : ReadRepository<TedarikciDokuman>, ITedarikciDokumanReadRepository
    {
        public TedarikciDokumanReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
