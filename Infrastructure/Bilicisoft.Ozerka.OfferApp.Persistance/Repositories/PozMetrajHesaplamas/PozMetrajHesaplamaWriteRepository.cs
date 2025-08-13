// src\Infrastructure\Bilicisoft.Ozerka.OfferApp.Persistance\Repositories\PozMetrajHesaplamas\PozMetrajHesaplamaWriteRepository.cs
using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajHesaplamas;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.PozMetrajHesaplamas
{
    public class PozMetrajHesaplamaWriteRepository : WriteRepository<PozMetrajHesaplama>, IPozMetrajHesaplamaWriteRepository
    {
        public PozMetrajHesaplamaWriteRepository(BilicisoftSPKDbContext context) : base(context) { }
    }
}