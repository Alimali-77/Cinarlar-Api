using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Taleps;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Taleps
{
    public class TalepWriteRepository : WriteRepository<Talep>, ITalepWriteRepository
    {
        public TalepWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
