using Bilicisoft.Ozerka.OfferApp.Application.Repositories;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.Repositories
{
    public class WriteRepository<T> : IWriteRepository<T> where T : BaseEntity
    {
        private readonly BilicisoftSPKDbContext _context;
        //IDbContextTransaction transaction = null;
        public WriteRepository(BilicisoftSPKDbContext context)
        {
            _context = context;
            //transaction = _context.Database.BeginTransaction();
        }

        public DbSet<T> Table => _context.Set<T>();

        public IQueryable<T> Query => _context.Set<T>().Where(x => x.Durum == Domain.Enums.CommonStatus.Active || x.Durum == Domain.Enums.CommonStatus.Deactive);

        // Performanslı
        private static readonly Func<BilicisoftSPKDbContext, long, Task<T>> GetByIdCompiled =
            EF.CompileAsyncQuery((BilicisoftSPKDbContext context, long id) => context.Set<T>().FirstOrDefault(x => x.Id == id));

        public async Task<bool> AddAsync(T entity, CancellationToken cancellationToken = default)
        {
            EntityEntry<T> entityEntry = await Table.AddAsync(entity, cancellationToken);
            return entityEntry.State == EntityState.Added;
        }

        public async Task AddRangeAsync(List<T> entities, CancellationToken cancellationToken = default)
        {
            await Table.AddRangeAsync(entities, cancellationToken);
        }

        public bool Remove(T entity)
        {
            EntityEntry<T> entityEntry = Table.Remove(entity);
            return entityEntry.State == EntityState.Deleted;
        }


        public async Task<bool> RemoveAsync(long id)
        {
            T entity = await GetByIdCompiled(_context, id);
            //T entity = await Table.FirstOrDefaultAsync(d => d.Id == id);
            return Remove(entity);
            //EntityEntry<T> entityEntry = Table.Remove(entity);
            //return entityEntry.State == EntityState.Deleted;
        }

        public void RemoveRange(List<T> entities)
        {
            Table.RemoveRange(entities);
        }

        public bool Update(T entity)
        {
            EntityEntry<T> entityEntry = Table.Update(entity);
            return entityEntry.State == EntityState.Modified;
        }

        public async Task<(bool result, T entity)> InsertAsync(T entity, CancellationToken cancellationToken = default)
        {
            EntityEntry<T> entityEntry = await Table.AddAsync(entity, cancellationToken);
            return (entityEntry.State == EntityState.Added, entityEntry.Entity);
        }

        public async Task<bool> UpdateAsync(T entity)
        {
            var data = await Table.CountAsync(x => x.Id == entity.Id);
            if (data == 0)
                return false;
            EntityEntry<T> entityEntry = Table.Update(entity);
            return entityEntry.State == EntityState.Modified;
        }

        public async Task<int> SaveAsync() // ToDo | UnitOfWork Kullanılacak.
         => await _context.SaveChangesAsync();

    }
}
