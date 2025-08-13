using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TalepMalzemeDetayYorums;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TalepMalzemeDetayYorums
{
    public class TalepMalzemeDetayYorumWriteRepository : WriteRepository<TalepMalzemeDetayYorum>, ITalepMalzemeDetayYorumWriteRepository
    {
        public TalepMalzemeDetayYorumWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
