using Bilicisoft.Ozerka.OfferApp.Application.Repositories.IhaleDokumans;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.IhaleDokumans
{
    public class IhaleDokumanReadRepository : ReadRepository<IhaleDokuman>, IIhaleDokumanReadRepository
    {
        public IhaleDokumanReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}