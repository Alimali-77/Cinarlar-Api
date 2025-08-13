// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Repositories\PozMetrajHesaplamas\PozMetrajHesaplamaReadRepository.cs
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajHesaplamas;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.PozMetrajHesaplamas
{
    public class PozMetrajHesaplamaReadRepository : ReadRepository<PozMetrajHesaplama>, IPozMetrajHesaplamaReadRepository
    {
        public PozMetrajHesaplamaReadRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}