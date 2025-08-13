using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Microsoft.EntityFrameworkCore;

namespace Bilicisoft.Ozerka.OfferApp.Application.Repositories;

public interface IRepository<T> where T : BaseEntity
{
    DbSet<T> Table { get; }
    IQueryable<T> Query { get; }
}
