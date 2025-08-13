using Bilicisoft.Ozerka.OfferApp.Application.Repositories.DigerGiders;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.DigerGiders
{
    public class DigerGiderWriteRepository : WriteRepository<DigerGider>, IDigerGiderWriteRepository
    {
        public DigerGiderWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}