using MIS.Application.Interfaces;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MIS.Infrastructure.Repositories
{
    public class GenericRepository<T> : IGenericRepository<T> where T : class
    {
        protected readonly DbContext _context;
        protected readonly DbSet<T> _dbSet;

        public GenericRepository(DbContext context)
        {
            _context = context;
            _dbSet = _context.Set<T>();
        }

        #region CRUD - Single
        public async Task<T> GetByIdAsync(int id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task<T> GetByIdAsync<TKey>(TKey id)
        {
            return await _dbSet.FindAsync(id);
        }

        public async Task AddAsync(T entity)
        {
            await _dbSet.AddAsync(entity);
        }

        public Task UpdateAsync(T entity)
        {
            _dbSet.Update(entity);
            return Task.CompletedTask;
        }

        public Task DeleteAsync(T entity)
        {
            _dbSet.Remove(entity);
            return Task.CompletedTask;
        }
        #endregion

        #region CRUD - Batch / Range
        public async Task AddRangeAsync(IEnumerable<T> entities)
        {
            await _dbSet.AddRangeAsync(entities);
        }

        public Task UpdateRangeAsync(IEnumerable<T> entities)
        {
            _dbSet.UpdateRange(entities);
            return Task.CompletedTask;
        }

        public Task DeleteRangeAsync(IEnumerable<T> entities)
        {
            _dbSet.RemoveRange(entities);
            return Task.CompletedTask;
        }
        #endregion

        #region Query by Predicate
        public async Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AsNoTracking().Where(predicate).ToListAsync();
        }

        public async Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate)
        {
            return await _dbSet.AsNoTracking().FirstOrDefaultAsync(predicate);
        }
        #endregion

        #region Specification-based Queries
        public async Task<IEnumerable<TResult>> ListAsync<TResult>(IBaseSpecification<T, TResult> spec)
        {
            var query = ApplySpecification(spec);

            if (spec.IsPagingEnabled)
            {
                query = query.Skip(spec.Skip).Take(spec.Take);
            }

            return await query.ToListAsync();
        }

        public async Task<TResult> FirstOrDefaultAsync<TResult>(IBaseSpecification<T, TResult> spec)
        {
            var query = ApplySpecification(spec);
            return await query.FirstOrDefaultAsync();
        }

        public async Task<int> CountAsync<TResult>(IBaseSpecification<T, TResult> spec)
        {
            var query = ApplySpecification(spec);
            return await query.CountAsync();
        }

        public async Task<bool> AnyAsync<TResult>(IBaseSpecification<T, TResult> spec)
        {
            var query = ApplySpecification(spec);
            return await query.AnyAsync();
        }

        public async Task<IEnumerable<TResult>> ListWithPagingAsync<TResult>(IBaseSpecification<T, TResult> spec)
        {
            var query = ApplySpecification(spec);

            if (spec.IsPagingEnabled)
            {
                query = query.Skip(spec.Skip).Take(spec.Take);
            }

            return await query.ToListAsync();
        }
        #endregion

        #region Private Helpers
        private IQueryable<TResult> ApplySpecification<TResult>(IBaseSpecification<T, TResult> spec)
        {
            IQueryable<T> query = _dbSet;

            // Apply tracking behavior
            if (!spec.TrackChanges)
            {
                query = query.AsNoTracking();
            }

            // Apply criteria (WHERE clause)
            if (spec.Criteria != null)
            {
                query = query.Where(spec.Criteria);
            }

            // Apply includes (eager loading navigation properties)
            if (spec.Includes != null && spec.Includes.Any())
            {
                query = spec.Includes.Aggregate(query,
                    (current, include) => current.Include(include));
            }

            // Apply string-based includes
            if (spec.IncludeStrings != null && spec.IncludeStrings.Any())
            {
                query = spec.IncludeStrings.Aggregate(query,
                    (current, includeString) => current.Include(includeString));
            }

            // Apply ordering
            if (spec.OrderBy != null)
            {
                query = spec.OrderBy(query);
            }
            else if (spec.OrderByDescending != null)
            {
                query = spec.OrderByDescending(query);
            }

            // Apply split query if enabled
            if (spec.IsSplitQuery)
            {
                query = query.AsSplitQuery();
            }

            // Apply projection (SELECT clause)
            if (spec.Selector != null)
            {
                return query.Select(spec.Selector);
            }

            // If no selector, try to cast (works when TResult = T)
            return query.Cast<TResult>();
        }
        #endregion
    }
}