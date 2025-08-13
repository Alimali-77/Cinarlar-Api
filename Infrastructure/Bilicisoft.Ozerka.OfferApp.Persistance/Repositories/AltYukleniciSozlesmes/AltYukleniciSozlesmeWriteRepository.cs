using Bilicisoft.Ozerka.OfferApp.Application.Repositories.AltYukleniciSozlesmes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.AltYukleniciSozlesmes
{
    public class AltYukleniciSozlesmeWriteRepository : WriteRepository<AltYukleniciSozlesme>, IAltYukleniciSozlesmeWriteRepository
    {
        public AltYukleniciSozlesmeWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}