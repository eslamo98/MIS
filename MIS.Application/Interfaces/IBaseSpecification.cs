using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace MIS.Application.Interfaces
{
    public interface IBaseSpecification<T, TResult>
    {
        Expression<Func<T, bool>> Criteria { get; set; }
        Expression<Func<T, TResult>> Selector { get; set; }
        List<Expression<Func<T, object>>> Includes { get; set; }
        List<string> IncludeStrings { get; set; }
        Func<IQueryable<T>, IOrderedQueryable<T>> OrderBy { get; set; }
        Func<IQueryable<T>, IOrderedQueryable<T>> OrderByDescending { get; set; }
        int Take { get; set; }
        int Skip { get; set; }
        bool IsPagingEnabled { get; set; }
        bool IsSplitQuery { get; set; }  // Fixed typo
        bool TrackChanges { get; set; }
    }
}