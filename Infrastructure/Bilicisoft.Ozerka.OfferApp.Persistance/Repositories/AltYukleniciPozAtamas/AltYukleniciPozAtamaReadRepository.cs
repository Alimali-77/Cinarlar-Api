using Bilicisoft.Ozerka.OfferApp.Application.Repositories.AltYukleniciPozAtamas;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.AltYukleniciPozAtamas
{
    public class AltYukleniciPozAtamaReadRepository : ReadRepository<AltYukleniciPozAtama>, IAltYukleniciPozAtamaReadRepository
    {
        public AltYukleniciPozAtamaReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}