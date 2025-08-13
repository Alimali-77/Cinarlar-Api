using Bilicisoft.Ozerka.OfferApp.Application.Repositories.AltYukleniciPozAtamas;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.AltYukleniciPozAtamas
{
    public class AltYukleniciPozAtamaWriteRepository : WriteRepository<AltYukleniciPozAtama>, IAltYukleniciPozAtamaWriteRepository
    {
        public AltYukleniciPozAtamaWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}