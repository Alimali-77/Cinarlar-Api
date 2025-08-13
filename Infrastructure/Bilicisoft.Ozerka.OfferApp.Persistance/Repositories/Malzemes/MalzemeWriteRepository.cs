using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Malzemes;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Malzemes;

public class MalzemeWriteRepository : WriteRepository<Malzeme>, IMalzemeWriteRepository
{
    public MalzemeWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
}
