using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciKisis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TedarikciKisis
{
    public class TedarikciKisiReadRepository : ReadRepository<TedarikciKisi>, ITedarikciKisiReadRepository
    {
        public TedarikciKisiReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
