using MIS.Application.Interfaces;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace MIS.Application.Specifications
{
    public abstract class BaseSpecification<T, TResult> : IBaseSpecification<T, TResult>
    {
        public Expression<Func<T, bool>> Criteria { get; set; }
        public Expression<Func<T, TResult>> Selector { get; set; }
        public List<Expression<Func<T, object>>> Includes { get; set; }
        public List<string> IncludeStrings { get; set; }
        public Func<IQueryable<T>, IOrderedQueryable<T>> OrderBy { get; set; }
        public Func<IQueryable<T>, IOrderedQueryable<T>> OrderByDescending { get; set; }
        public int Take { get; set; }
        public int Skip { get; set; }
        public bool IsPagingEnabled { get; set; }
        public bool IsSplitQuery { get; set; }
        public bool TrackChanges { get; set; }

        protected BaseSpecification()
        {
            Includes = new List<Expression<Func<T, object>>>();
            IncludeStrings = new List<string>();
            TrackChanges = false;
            IsPagingEnabled = false;
            IsSplitQuery = false;
        }

        protected BaseSpecification(Expression<Func<T, bool>> criteria) : this()
        {
            Criteria = criteria;
        }

        #region Criteria Methods

        /// <summary>
        /// Sets the WHERE clause criteria
        /// </summary>
        protected virtual void AddCriteria(Expression<Func<T, bool>> criteria)
        {
            Criteria = criteria;
        }

        /// <summary>
        /// Combines existing criteria with AND logic
        /// </summary>
        protected virtual void AndCriteria(Expression<Func<T, bool>> criteria)
        {
            if (Criteria == null)
            {
                Criteria = criteria;
            }
            else
            {
                Criteria = CombineExpressions(Criteria, criteria, Expression.AndAlso);
            }
        }

        /// <summary>
        /// Combines existing criteria with OR logic
        /// </summary>
        protected virtual void OrCriteria(Expression<Func<T, bool>> criteria)
        {
            if (Criteria == null)
            {
                Criteria = criteria;
            }
            else
            {
                Criteria = CombineExpressions(Criteria, criteria, Expression.OrElse);
            }
        }

        #endregion

        #region Include Methods

        /// <summary>
        /// Adds an include for eager loading navigation properties
        /// </summary>
        protected virtual void AddInclude(Expression<Func<T, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }

        /// <summary>
        /// Adds multiple includes at once
        /// </summary>
        protected virtual void AddIncludes(params Expression<Func<T, object>>[] includeExpressions)
        {
            foreach (var include in includeExpressions)
            {
                Includes.Add(include);
            }
        }

        /// <summary>
        /// Adds a string-based include for nested navigation properties
        /// Example: "Order.Customer.Address"
        /// </summary>
        protected virtual void AddInclude(string includeString)
        {
            IncludeStrings.Add(includeString);
        }

        /// <summary>
        /// Adds multiple string-based includes at once
        /// </summary>
        protected virtual void AddIncludes(params string[] includeStrings)
        {
            foreach (var include in includeStrings)
            {
                IncludeStrings.Add(include);
            }
        }

        #endregion

        #region Ordering Methods

        /// <summary>
        /// Adds ascending order by a single property
        /// </summary>
        protected virtual void ApplyOrderBy(Expression<Func<T, object>> orderByExpression)
        {
            OrderBy = query => query.OrderBy(orderByExpression);
        }

        /// <summary>
        /// Adds descending order by a single property
        /// </summary>
        protected virtual void ApplyOrderByDescending(Expression<Func<T, object>> orderByDescendingExpression)
        {
            OrderByDescending = query => query.OrderByDescending(orderByDescendingExpression);
        }

        /// <summary>
        /// Adds custom ordering logic
        /// </summary>
        protected virtual void ApplyCustomOrdering(Func<IQueryable<T>, IOrderedQueryable<T>> orderingFunc)
        {
            OrderBy = orderingFunc;
        }

        /// <summary>
        /// Adds multiple orderings (OrderBy, ThenBy, ThenByDescending, etc.)
        /// </summary>
        protected virtual void ApplyComplexOrdering(Func<IQueryable<T>, IOrderedQueryable<T>> orderingFunc)
        {
            OrderBy = orderingFunc;
        }

        #endregion

        #region Projection Methods

        /// <summary>
        /// Sets the SELECT projection
        /// </summary>
        protected virtual void ApplySelector(Expression<Func<T, TResult>> selector)
        {
            Selector = selector;
        }

        #endregion

        #region Paging Methods

        /// <summary>
        /// Enables paging with skip and take values
        /// </summary>
        protected virtual void ApplyPaging(int skip, int take)
        {
            Skip = skip;
            Take = take;
            IsPagingEnabled = true;
        }

        /// <summary>
        /// Enables paging based on page number and page size
        /// </summary>
        protected virtual void ApplyPaging(int pageNumber, int pageSize, out int skip, out int take)
        {
            skip = (pageNumber - 1) * pageSize;
            take = pageSize;
            Skip = skip;
            Take = take;
            IsPagingEnabled = true;
        }

        /// <summary>
        /// Disables paging
        /// </summary>
        protected virtual void DisablePaging()
        {
            IsPagingEnabled = false;
            Skip = 0;
            Take = 0;
        }

        #endregion

        #region Configuration Methods

        /// <summary>
        /// Enables change tracking for the query
        /// </summary>
        protected virtual void EnableTracking()
        {
            TrackChanges = true;
        }

        /// <summary>
        /// Disables change tracking for the query (default)
        /// </summary>
        protected virtual void DisableTracking()
        {
            TrackChanges = false;
        }

        /// <summary>
        /// Enables split query for better performance with multiple includes
        /// </summary>
        protected virtual void EnableSplitQuery()
        {
            IsSplitQuery = true;
        }

        /// <summary>
        /// Disables split query (default)
        /// </summary>
        protected virtual void DisableSplitQuery()
        {
            IsSplitQuery = false;
        }

        #endregion

        #region Helper Methods

        /// <summary>
        /// Combines two expressions with a binary operation (AND/OR)
        /// </summary>
        private Expression<Func<T, bool>> CombineExpressions(
            Expression<Func<T, bool>> expr1,
            Expression<Func<T, bool>> expr2,
            Func<Expression, Expression, BinaryExpression> combiner)
        {
            var parameter = Expression.Parameter(typeof(T));

            var leftVisitor = new ReplaceExpressionVisitor(expr1.Parameters[0], parameter);
            var left = leftVisitor.Visit(expr1.Body);

            var rightVisitor = new ReplaceExpressionVisitor(expr2.Parameters[0], parameter);
            var right = rightVisitor.Visit(expr2.Body);

            return Expression.Lambda<Func<T, bool>>(combiner(left, right), parameter);
        }

        /// <summary>
        /// Expression visitor to replace parameters when combining expressions
        /// </summary>
        private class ReplaceExpressionVisitor : ExpressionVisitor
        {
            private readonly Expression _oldValue;
            private readonly Expression _newValue;

            public ReplaceExpressionVisitor(Expression oldValue, Expression newValue)
            {
                _oldValue = oldValue;
                _newValue = newValue;
            }

            public override Expression Visit(Expression node)
            {
                if (node == _oldValue)
                    return _newValue;
                return base.Visit(node);
            }
        }

        #endregion
    }
}