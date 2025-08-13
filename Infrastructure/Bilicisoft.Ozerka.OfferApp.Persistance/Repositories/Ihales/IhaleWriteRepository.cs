using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Ihales;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Ihales
{
    public class IhaleWriteRepository : WriteRepository<Ihale>, IIhaleWriteRepository
    {
        public IhaleWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}