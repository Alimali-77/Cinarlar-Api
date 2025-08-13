using Bilicisoft.Ozerka.OfferApp.Application.UnitOfWork;
using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Repositories
{
	public interface IWriteRepository<T> : IRepository<T> where T : BaseEntity
    {
        Task<(bool result, T entity)> InsertAsync(T entity, CancellationToken cancellationToken = default);
        Task<bool> UpdateAsync(T entity);
        Task<bool> AddAsync(T entity, CancellationToken cancellationToken = default);
		Task AddRangeAsync(List<T> entities, CancellationToken cancellationToken = default);
		bool Remove(T entity);
        Task<bool> RemoveAsync(long id);
        void RemoveRange(List<T> entities);
		bool Update(T entity);
		Task<int> SaveAsync(); // ToDo - UnitOfWork varsa gerek yok, silinebilir.
	}
}
