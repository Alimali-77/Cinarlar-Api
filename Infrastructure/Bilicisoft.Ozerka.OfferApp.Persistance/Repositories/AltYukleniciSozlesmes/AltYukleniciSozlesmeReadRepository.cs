using Bilicisoft.Ozerka.OfferApp.Application.Repositories.AltYukleniciSozlesmes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.AltYukleniciSozlesmes
{
    public class AltYukleniciSozlesmeReadRepository : ReadRepository<AltYukleniciSozlesme>, IAltYukleniciSozlesmeReadRepository
    {
        public AltYukleniciSozlesmeReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}