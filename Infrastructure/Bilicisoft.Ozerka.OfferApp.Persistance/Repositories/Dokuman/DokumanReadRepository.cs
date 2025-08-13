using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Dokumans;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Dokumans
{
    public class DokumanReadRepository : ReadRepository<Dokuman>, IDokumanReadRepository
    {
        public DokumanReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}