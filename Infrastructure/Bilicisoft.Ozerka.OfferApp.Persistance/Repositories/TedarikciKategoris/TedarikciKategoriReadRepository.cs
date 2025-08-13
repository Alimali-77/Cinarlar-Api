using Bilicisoft.Ozerka.OfferApp.Application.Repositories.TedarikciKategoris;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.TedarikciKategoris
{
    public class TedarikciKategoriReadRepository : ReadRepository<TedarikciKategori>, ITedarikciKategoriReadRepository
    {
        public TedarikciKategoriReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}
