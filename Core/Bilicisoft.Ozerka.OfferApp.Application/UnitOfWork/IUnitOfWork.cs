using Microsoft.EntityFrameworkCore.Storage;

namespace Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork
{
    public interface IUnitOfWork : IDisposable
    {
        Task<IDbContextTransaction> BeginTransactionAsync(CancellationToken cancellationToken = default);        
        Task<int> ContextSaveChangesAsync(CancellationToken cancellationToken = default, bool state = true);
        Task<int> SaveChangesAsync(CancellationToken cancellationToken = default);
        Task<bool> TransactionCommitAsync(IDbContextTransaction transaction, CancellationToken cancellationToken = default);
    }
}
