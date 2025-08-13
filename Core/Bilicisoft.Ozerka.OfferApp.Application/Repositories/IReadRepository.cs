using Bilicisoft.Ozerka.OfferApp.Domain.Entities.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Text;
using System.Threading.Tasks;

namespace Bilicisoft.Ozerka.OfferApp.Application.Repositories
{
	public interface IReadRepository<T> : IRepository<T> where T : BaseEntity
    {
		IQueryable<T> GetAll(bool tracking = true);
		IQueryable<T> GetWhere(Expression<Func<T, bool>> expression, bool tracking = true);
		Task<T> GetSingleAsync(Expression<Func<T, bool>> expression, bool tracking = true);
		Task<T> GetFirstByExpiression(Expression<Func<T, bool>> expression,bool tracking = true);
        Task<T> GetByIdAsync(int id, bool tracking = true);
		Task<T> GetByIdAsync(int id); // Default Tracking => False

    }
}
