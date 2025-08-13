using Bilicisoft.Ozerka.OfferApp.Application.Repositories;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
using Microsoft.EntityFrameworkCore;
using System.Linq.Expressions;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories
{
    public class ReadRepository<T> : IReadRepository<T> where T : BaseEntity
    {
        private readonly BilicisoftSPKDbContext _context;
        public ReadRepository(BilicisoftSPKDbContext context)
        {
            _context = context;
        }

        public DbSet<T> Table => _context.Set<T>();
        public IQueryable<T> Query => _context.Set<T>().Where(x => x.Durum == Domain.Enums.CommonStatus.Active || x.Durum == Domain.Enums.CommonStatus.Deactive);

        // Performanslı
        private static readonly Func<BilicisoftSPKDbContext, int, bool, Task<T>> GetByIdCompiled =
            EF.CompileAsyncQuery((BilicisoftSPKDbContext context, int id, bool tracking) =>
            tracking == true
            ? context.Set<T>().FirstOrDefault(x => x.Id == id)
            : context.Set<T>().AsNoTracking().FirstOrDefault(x => x.Id == id));

        private static readonly Func<BilicisoftSPKDbContext, Expression<Func<T, bool>>, bool, Task<T>> GetFirstByExpiressionCompiled =
            EF.CompileAsyncQuery((BilicisoftSPKDbContext context, Expression<Func<T, bool>> expression, bool tracking) =>
            tracking == true
            ? context.Set<T>().FirstOrDefault(expression)
            : context.Set<T>().AsNoTracking().FirstOrDefault(expression));

        public IQueryable<T> GetAll(bool tracking = true)
        {
            var query = Table.AsQueryable();
            if (!tracking)
                query = query.AsNoTracking();
            return query;
        }

        public async Task<T> GetByIdAsync(int id)
        {
            return await GetByIdCompiled(_context, id, false); // ToDo
        }

        public async Task<T> GetByIdAsync(int id, bool tracking = true)
        {
            var query = Table.AsQueryable();
            if (!tracking)
                query = query.AsNoTracking();
            //return await query.FindAsync(Guid.Parse(id)); // ERROR
            return await query.FirstOrDefaultAsync(x => x.Id == id); // MARKER PATTERN

            // return await Table.FindAsync(Guid.Parse(id));
            // return await Table.FirstOrDefaultAsync(f => f.Id == Guid.Parse(id)); // ToDo
        }

        public async Task<T> GetSingleAsync(Expression<Func<T, bool>> expression, bool tracking = true)
        {
            var query = Table.AsQueryable();
            if (!tracking)
                query = Table.AsNoTracking();
            return await query.FirstOrDefaultAsync(expression);
        }

        public async Task<T> GetFirstByExpiression(Expression<Func<T, bool>> expression, bool tracking = true)
        {
            return await GetFirstByExpiressionCompiled(_context, expression, tracking);
        }

        public IQueryable<T> GetWhere(Expression<Func<T, bool>> expression, bool tracking = true)
        {
            var query = Table.Where(expression);
            if (!tracking)
                query = query.AsNoTracking();
            return query;
        }

        //public IQueryable<T> GetWhere(Expression<Func<T, bool>> expression)
        //{
        //    return Table.Where(expression);
        //}

    }
}
