using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Dokumans;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Dokumans
{
    public class DokumanWriteRepository : WriteRepository<Dokuman>, IDokumanWriteRepository
    {
        public DokumanWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}