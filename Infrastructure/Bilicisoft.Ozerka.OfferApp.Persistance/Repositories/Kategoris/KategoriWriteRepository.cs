using Bilicisoft.Ozerka.OfferApp.Application.Repositories.Kategoris;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.Kategoris;

public class KategoriWriteRepository : WriteRepository<Kategori>, IKategoriWriteRepository
{
    public KategoriWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
}
