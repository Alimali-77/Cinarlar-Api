using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Musteris;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Musteris
{
    public class MusteriWriteRepository : WriteRepository<Musteri>, IMusteriWriteRepository
    {
        public MusteriWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}