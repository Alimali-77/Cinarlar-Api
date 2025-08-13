using Bilicisoft.Ozerka.OfferApp.Application.Repositories.ProjeOnays;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.ProjeOnays
{
    public class ProjeOnayWriteRepository : WriteRepository<ProjeOnay>, IProjeOnayWriteRepository
    {
        public ProjeOnayWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}