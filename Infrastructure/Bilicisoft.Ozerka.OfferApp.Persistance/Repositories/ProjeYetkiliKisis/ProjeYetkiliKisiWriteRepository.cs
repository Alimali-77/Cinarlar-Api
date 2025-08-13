using Bilicisoft.Ozerka.OfferApp.Application.Repositories.ProjeYetkiliKisis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.ProjeYetkiliKisis
{
    public class ProjeYetkiliKisiWriteRepository : WriteRepository<ProjeYetkiliKisi>, IProjeYetkiliKisiWriteRepository
    {
        public ProjeYetkiliKisiWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}