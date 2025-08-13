using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozKitabis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.PozKitabis
{
    public class PozKitabiWriteRepository : WriteRepository<PozKitabi>, IPozKitabiWriteRepository
    {
        public PozKitabiWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}