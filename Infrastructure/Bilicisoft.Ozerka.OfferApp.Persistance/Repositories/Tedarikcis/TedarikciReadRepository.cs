using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Tedarikcis;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Tedarikcis
{
    public class TedarikciReadRepository : ReadRepository<Tedarikci>, ITedarikciReadRepository
    {
        public TedarikciReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
