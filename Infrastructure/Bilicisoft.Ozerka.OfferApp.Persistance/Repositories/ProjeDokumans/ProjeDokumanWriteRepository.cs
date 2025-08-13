using Bilicisoft.Ozerka.OfferApp.Application.Repositories.ProjeDokumans;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.ProjeDokumans
{
    public class ProjeDokumanWriteRepository : WriteRepository<ProjeDokuman>, IProjeDokumanWriteRepository
    {
        public ProjeDokumanWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}