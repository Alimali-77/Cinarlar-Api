using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SozlesmeDokumans;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.SozlesmeDokumans
{
    public class SozlesmeDokumanWriteRepository : WriteRepository<SozlesmeDokuman>, ISozlesmeDokumanWriteRepository
    {
        public SozlesmeDokumanWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}