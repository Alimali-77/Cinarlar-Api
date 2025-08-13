using Bilicisoft.Ozerka.OfferApp.Application.Repositories.ProjeOnays;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.ProjeOnays
{
    public class ProjeOnayReadRepository : ReadRepository<ProjeOnay>, IProjeOnayReadRepository
    {
        public ProjeOnayReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}