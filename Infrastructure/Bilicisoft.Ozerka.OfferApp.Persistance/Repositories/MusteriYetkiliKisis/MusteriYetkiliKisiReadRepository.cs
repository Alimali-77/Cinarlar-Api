using Bilicisoft.Ozerka.OfferApp.Application.Repositories.MusteriYetkiliKisis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.MusteriYetkiliKisis
{
    public class MusteriYetkiliKisiReadRepository : ReadRepository<MusteriYetkiliKisi>, IMusteriYetkiliKisiReadRepository
    {
        public MusteriYetkiliKisiReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}