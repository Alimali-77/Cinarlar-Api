using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Ihales;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Ihales
{
    public class IhaleReadRepository : ReadRepository<Ihale>, IIhaleReadRepository
    {
        public IhaleReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}