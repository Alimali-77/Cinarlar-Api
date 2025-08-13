using Bilicisoft.Ozerka.OfferApp.Application.Repositories.YaklasikMaliyets;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.YaklasikMaliyets
{
    public class YaklasikMaliyetWriteRepository : WriteRepository<YaklasikMaliyet>, IYaklasikMaliyetWriteRepository
    {
        public YaklasikMaliyetWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}