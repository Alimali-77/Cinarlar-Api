using Bilicisoft.Ozerka.OfferApp.Application.Repositories.ProjeYetkiliKisis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.ProjeYetkiliKisis
{
    public class ProjeYetkiliKisiReadRepository : ReadRepository<ProjeYetkiliKisi>, IProjeYetkiliKisiReadRepository
    {
        public ProjeYetkiliKisiReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}