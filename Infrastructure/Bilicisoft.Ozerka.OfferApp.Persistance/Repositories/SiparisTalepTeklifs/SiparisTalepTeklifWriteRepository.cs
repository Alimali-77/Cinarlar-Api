using Bilicisoft.Ozerka.OfferApp.Application.Repositories.SiparisTalepTeklifs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.SiparisTalepTeklifs
{
    public class SiparisTalepTeklifWriteRepository : WriteRepository<SiparisTalepTeklif>, ISiparisTalepTeklifWriteRepository
    {
        public SiparisTalepTeklifWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
