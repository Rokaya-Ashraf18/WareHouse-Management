using LogicStock.DAL.Context;
using LogicStock.DAL.Repositories.Abstraction;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Text;

namespace LogicStock.DAL.Repositories.Implementation
{
    public class Repository<T> : IRepository<T> where T : class
    {
        public AppDbContext _context;

        public Repository(AppDbContext context)
        {
            this._context = context;
        }

        public async Task AddAsync(T entity)
        {
            if (entity != null)
            {
                await _context.Set<T>().AddAsync(entity);
            }
        }

        public async Task DeleteAsync(int id)
        {
            T? del = await _context.Set<T>().FindAsync(id);
            if (del != null)
            {
                _context.Set<T>().Remove(del);
            }
        }
        public async Task<T?> GetByIdAsync(
              int id,
                params Expression<Func<T, object>>[] includes)
          {
            IQueryable<T> query = _context.Set<T>();

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.FirstOrDefaultAsync(e =>
                EF.Property<int>(e, "Id") == id);
        }
        public async Task<IEnumerable<T>> GetAllAsync(
          params Expression<Func<T, object>>[] includes)
        {
            IQueryable<T> query = _context.Set<T>();

            foreach (var include in includes)
            {
                query = query.Include(include);
            }

            return await query.ToListAsync();
        }

        //virtual public async Task<IEnumerable<T>> GetAllAsync(params Expression<Func<T, object>>[] includes)
        //{
        //    return await _context.Set<T>().ToListAsync();
        //}

        //virtual public async Task<T?> GetByIdAsync(int id, params Expression<Func<T, object>>[] includes)
        //{
        //    return await _context.Set<T>().FindAsync(id);
        //}

        public async Task SaveAsync()
        {
            await _context.SaveChangesAsync();
        }

        public async Task Update(int id, T entity)
        {
            T? obj = await _context.Set<T>().FindAsync(id);

            if (obj != null)
            {
                _context.Entry(obj).CurrentValues.SetValues(entity);
            }
        }
    }
}
