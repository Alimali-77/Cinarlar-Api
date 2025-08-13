using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciSubes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TedarikciSubes
{
    public class TedarikciSubeWriteRepository : WriteRepository<TedarikciSube>, ITedarikciSubeWriteRepository
    {
        public TedarikciSubeWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
