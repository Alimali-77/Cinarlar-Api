using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepGiders;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepGiders
{
    public class TalepGiderWriteRepository : WriteRepository<TalepGider>, ITalepGiderWriteRepository
    {
        public TalepGiderWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
