using Bilicisoft.External.SPK.Application.Utility;
using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using Bilicisoft.Ozerka.OfferApp.Persistance.Contexts;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;

namespace Bilicisoft.Ozerka.OfferApp.Persistance.UnitOfWork
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly BilicisoftSPKDbContext _context;
        public (long id, string userName) _adminUser { get; set; }
        public UnitOfWork(BilicisoftSPKDbContext context, IClientUtility clientUtility)
        {
            _context = context;
            _adminUser = clientUtility.GetAdminUser();
        }

        // Transaction Başlatma Metodu

        public async Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default) => await _context.Database.BeginTransactionAsync(cancellationToken);
        // OK
        public async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            var datas = _context.ChangeTracker.Entries<Talep>();
            foreach (var data in datas)
            {
                //_ = data.State switch
                //{
                //    // EntityState.Added => data.Entity.CreatedDate = DateTime.UtcNow,
                //    EntityState.Added => data.Entity.EkleyenId = _adminUser.id,
                //    EntityState.Modified => data.Entity.GuncelleyenId = _adminUser.id,
                //    _ => data.Property(p => p.EkleyenId).CurrentValue
                //};

                if (data.State == EntityState.Added)
                {
                    data.Entity.EkleyenId = _adminUser.id;
                }

                if (data.State == EntityState.Modified)
                {

                    var _ekleyen = _context.Taleps.Where(x => x.Id == data.Entity.Id).Select(s => s.EkleyenId).FirstOrDefault();
                    data.Entity.EkleyenId = _ekleyen;
                    data.Entity.GuncelleyenId = _adminUser.id;
                }

                //if (data.State == EntityState.Added)
                //{
                //    data.Property(p => p.EkleyenId)
                //        .CurrentValue = _adminUser.id;
                //}
                //else
                //{
                //    data.Property(p => p.EkleyenId)
                //       .CurrentValue = data.Property(p => p.EkleyenId)
                //       .CurrentValue;
                //}

                //if (data.State == EntityState.Modified)
                //{
                //    //data.Property(p => p.GuncellemeTarih)
                //    //    .CurrentValue = System.DateTime.Now;
                //}
            }

            //var datas = _context.ChangeTracker.Entries<BaseEntity>();
            //foreach (var data in datas)
            //{
            //    if (data.State == EntityState.Added)
            //    {
            //        data.Property(p => p.EklemeTarih)
            //            .CurrentValue = System.DateTime.Now;
            //    }

            //    if (data.State == EntityState.Modified)
            //    {
            //        data.Property(p => p.GuncellemeTarih)
            //            .CurrentValue = System.DateTime.Now;

            //        //data.Property(p => p.CreatedDate)
            //        //    .CurrentValue = data.Entity.CreatedDate;
            //    }
            //}
            return await _context.SaveChangesAsync(cancellationToken);
        }

        // OK
        public async Task<bool> TransactionCommitAsync(IDbContextTransaction transaction, CancellationToken cancellationToken = default)
        {
            // Temel Kullanım
            //await transaction.CommitAsync();
            var result = true;
            try
            {
                var datas = _context.ChangeTracker.Entries<BaseEntity>();

                foreach (var data in datas)
                {
                    if (data.State == EntityState.Added)
                    {
                        data.Entity.EklemeTarih = DateTime.Now;
                    }
                    if (data.State == EntityState.Modified)
                    {
                        data.Entity.GuncellemeTarih = DateTime.Now;
                    }

                    //_ = data.State switch
                    //{
                    //    EntityState.Added => data.Entity.CreatedDate = DateTime.UtcNow,
                    //    EntityState.Modified => data.Entity.UpdatedDate = DateTime.UtcNow,
                    //    _ => DateTime.UtcNow // ToDo
                    //};
                }

                await _context.SaveChangesAsync(cancellationToken);
                _ = transaction.CommitAsync(cancellationToken);
                // throw new Exception("Test-Error");                    
            }
            catch (Exception)
            {
                //Log Exception Handling message                      
                result = false;
                _ = transaction.RollbackAsync(); // ToDo, cancellationToken koyulabilir mi ?
            }

            return result;
        }

        // OK
        public async Task<int> ContextSaveChangesAsync(CancellationToken cancellationToken = default, bool state = true)
        {
            var datas = _context.ChangeTracker.Entries<BaseEntity>();
            foreach (var data in datas)
            {
                if (data.State == EntityState.Added)
                {
                    data.Property(p => p.EklemeTarih)
                        .CurrentValue = DateTime.Now;
                }
                if (data.State == EntityState.Modified)
                {
                    data.Property(p => p.GuncellemeTarih)
                        .CurrentValue = DateTime.Now;

                }

                //_ = data.State switch
                //{
                //    EntityState.Added => data.Entity.CreatedDate = DateTime.UtcNow,
                //    EntityState.Modified => data.Entity.UpdatedDate = DateTime.UtcNow,
                //    _ => DateTime.UtcNow // ToDo
                //};
            }
            var result = await _context.SaveChangesAsync(cancellationToken);
            return result;
        }

        private bool _disposedValue = false; // To detect redundant calls  

        protected virtual void Dispose(bool disposing)
        {
            if (_disposedValue) return;

            if (disposing)
            {
                //dispose managed state (managed objects).  
            }

            // free unmanaged resources (unmanaged objects) and override a finalizer below.  
            // set large fields to null.  

            _disposedValue = true;
        }

        public void Dispose()
        {
            // Do not change this code. Put cleanup code in Dispose(bool disposing) above.  
            Dispose(true);
            // uncomment the following line if the finalizer is overridden above.  
            GC.SuppressFinalize(this);
        }

        #region Old Method
        /*
         public async Task<bool> TransactionSaveChangesAsync()
        {
            bool result = true;
            using (var dbContextTransaction = await _context.Database.BeginTransactionAsync())
            {
                try
                {
                    var datas = _context.ChangeTracker.Entries<BaseEntity>();

                    foreach (var data in datas)
                    {
                        _ = data.State switch
                        {
                            EntityState.Added => data.Entity.CreatedDate = DateTime.UtcNow,
                            EntityState.Modified => data.Entity.UpdatedDate = DateTime.UtcNow,
                            _ => DateTime.UtcNow // ToDo
                        };
                    }

                    await _context.SaveChangesAsync();
                    _ = dbContextTransaction.CommitAsync();
                    // throw new Exception("Test-Error");                    
                }
                catch (Exception)
                {
                    //Log Exception Handling message                      
                    result = false;
                    _ = dbContextTransaction.RollbackAsync();
                }
            }

            return result;
        } 
        */
        #endregion
    }
}
