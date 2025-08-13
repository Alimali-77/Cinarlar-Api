using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Sozlesmes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Sozlesmes
{
    public class SozlesmeWriteRepository : WriteRepository<Sozlesme>, ISozlesmeWriteRepository
    {
        public SozlesmeWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}