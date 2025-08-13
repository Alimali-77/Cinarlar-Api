using Bilicisoft.Ozerka.OfferApp.Application.Repositories.IhaleDokumans;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.IhaleDokumans
{
    public class IhaleDokumanWriteRepository : WriteRepository<IhaleDokuman>, IIhaleDokumanWriteRepository
    {
        public IhaleDokumanWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}