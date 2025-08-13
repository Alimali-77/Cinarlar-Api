using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Sozlesmes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Sozlesmes
{
    public class SozlesmeReadRepository : ReadRepository<Sozlesme>, ISozlesmeReadRepository
    {
        public SozlesmeReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}