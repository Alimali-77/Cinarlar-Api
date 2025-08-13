using Bilicisoft.Ozerka.OfferApp.Application.Repositories.PozMetrajs;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using Bilicisoft.Ozerka.OfferApp.Domain.Enums;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories.PozMetrajs
{
    public class PozMetrajReadRepository : ReadRepository<PozMetraj>, IPozMetrajReadRepository
    {
        public PozMetrajReadRepository(BilicisoftSPKDbContext context) : base(context) { }

    }
}