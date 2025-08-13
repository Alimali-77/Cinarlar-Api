using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Projes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Projes
{
    public class ProjeWriteRepository : WriteRepository<Proje>, IProjeWriteRepository
    {
        public ProjeWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}