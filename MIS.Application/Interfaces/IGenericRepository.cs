using System;
using System.Collections.Generic;
using System.Linq.Expressions;
using System.Threading.Tasks;

namespace MIS.Application.Interfaces
{
    public interface IGenericRepository<T> where T : class
    {
        #region CRUD - Single Entity
        Task<T> GetByIdAsync(int id);
        Task<T> GetByIdAsync<TKey>(TKey id);
        Task AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        #endregion

        #region CRUD - Batch / Range Operations
        Task AddRangeAsync(IEnumerable<T> entities);
        Task UpdateRangeAsync(IEnumerable<T> entities);
        Task DeleteRangeAsync(IEnumerable<T> entities);
        #endregion

        #region Query by Predicate
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T> FirstOrDefaultAsync(Expression<Func<T, bool>> predicate);
        #endregion

        #region Specification-based Queries
        Task<IEnumerable<TResult>> ListAsync<TResult>(IBaseSpecification<T, TResult> specification);
        Task<TResult> FirstOrDefaultAsync<TResult>(IBaseSpecification<T, TResult> specification);
        Task<int> CountAsync<TResult>(IBaseSpecification<T, TResult> specification);
        Task<bool> AnyAsync<TResult>(IBaseSpecification<T, TResult> specification);
        #endregion

        #region Paging / Advanced Queries
        Task<IEnumerable<TResult>> ListWithPagingAsync<TResult>(IBaseSpecification<T, TResult> specification);
        #endregion
    }
}