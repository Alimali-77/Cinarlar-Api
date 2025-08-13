using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Musteris;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Musteris
{
    public class MusteriReadRepository : ReadRepository<Musteri>, IMusteriReadRepository
    {
        public MusteriReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}