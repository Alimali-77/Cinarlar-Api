using Bilicisoft.Ozerka.OfferApp.Application.Repositories.IsGrubus;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.IsGrubus
{
    public class IsGrubuReadRepository : ReadRepository<IsGrubu>, IIsGrubuReadRepository
    {
        public IsGrubuReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}