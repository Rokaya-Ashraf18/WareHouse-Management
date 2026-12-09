using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace LogicStock.DAL.Repositories.Abstraction
{
    public interface IRepository<T>
    {
        Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes);
        Task<IEnumerable<T>>GetAllAsync(params Expression<Func<T, object>>[] includes);
        Task AddAsync(T entity);
        Task Update(int id, T entity);
        Task DeleteAsync(int id);
        Task SaveAsync();
    }
}
