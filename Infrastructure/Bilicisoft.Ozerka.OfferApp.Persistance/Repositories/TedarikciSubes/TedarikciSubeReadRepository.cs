using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciSubes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TedarikciSubes
{
    public class TedarikciSubeReadRepository : ReadRepository<TedarikciSube>, ITedarikciSubeReadRepository
    {
        public TedarikciSubeReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
