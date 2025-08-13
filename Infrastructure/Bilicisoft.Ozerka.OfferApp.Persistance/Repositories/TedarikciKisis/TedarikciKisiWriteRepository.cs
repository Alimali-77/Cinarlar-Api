using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciKisis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TedarikciKisis
{
    public class TedarikciKisiWriteRepository : WriteRepository<TedarikciKisi>, ITedarikciKisiWriteRepository
    {
        public TedarikciKisiWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
