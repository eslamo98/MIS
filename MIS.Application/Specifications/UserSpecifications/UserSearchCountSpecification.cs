using MIS.Application.Common.Models;
using MIS.Application.Specifications;
using MIS.Domain.Entities;
using System;
using System.Linq;

namespace MIS.Application.Specifications.UserSpecifications
{
    /// <summary>
    /// User count specification for pagination
    /// Same filtering as UserSearchSpecification but without pagination and ordering
    /// Used to get the total count of matching records
    /// </summary>
    public class UserSearchCountSpecification : BaseSpecification<User, int>
    {
        public UserSearchCountSpecification(UserParameters parameters) : base(BuildCriteria(parameters))
        {
            // Set selector to count
            Selector = u => 1;

            // No pagination for count
            IsPagingEnabled = false;

            // No ordering for count
            // OrderBy and OrderByDescending remain null
        }

        /// <summary>
        /// Builds the exact same criteria as UserSearchSpecification
        /// Ensures consistent filtering between count and data queries
        /// </summary>
        private static System.Linq.Expressions.Expression<Func<User, bool>> BuildCriteria(UserParameters parameters)
        {
            // Start with a default predicate that matches all
            System.Linq.Expressions.Expression<Func<User, bool>> criteria = u => true;

            // Filter by active status if specified
            if (parameters.IsActive.HasValue)
            {
                criteria = AndCriteria(criteria, u => u.IsActive == parameters.IsActive.Value);
            }

            // Filter by status enum if specified
            if (parameters.StatusId.HasValue)
            {
                var statusEnum = (MIS.Domain.Common.StatusEnum)parameters.StatusId.Value;
                criteria = AndCriteria(criteria, u => u.Status == statusEnum);
            }

            // Filter by creation date range
            if (parameters.CreatedFromDate.HasValue)
            {
                criteria = AndCriteria(criteria, u => u.CreatedAt >= parameters.CreatedFromDate.Value);
            }

            if (parameters.CreatedToDate.HasValue)
            {
                var endDate = parameters.CreatedToDate.Value.AddDays(1);
                criteria = AndCriteria(criteria, u => u.CreatedAt < endDate);
            }

            // Filter by last login date range
            if (parameters.LastLoginFromDate.HasValue)
            {
                criteria = AndCriteria(criteria, u => u.LastLogin >= parameters.LastLoginFromDate.Value);
            }

            if (parameters.LastLoginToDate.HasValue)
            {
                var endDate = parameters.LastLoginToDate.Value.AddDays(1);
                criteria = AndCriteria(criteria, u => u.LastLogin < endDate);
            }

            // Filter by role if specified
            if (!string.IsNullOrEmpty(parameters.RoleName))
            {
                criteria = AndCriteria(criteria, u => u.UserRoles.Any(ur => ur.Role.Name == parameters.RoleName));
            }

            // Search by SearchTerm - searches multiple fields
            if (!string.IsNullOrEmpty(parameters.SearchTerm))
            {
                var searchTerm = parameters.SearchTerm.Trim().ToLower();
                criteria = AndCriteria(criteria, u =>
                    u.UserName.ToLower().Contains(searchTerm) ||
                    u.Email.ToLower().Contains(searchTerm) ||
                    u.Nickname.ToLower().Contains(searchTerm) ||
                    u.PhoneNumber.ToLower().Contains(searchTerm) ||
                    u.NationalId.Contains(searchTerm)
                );
            }

            return criteria;
        }

        /// <summary>
        /// Helper method to combine two predicates with AND logic
        /// </summary>
        private static System.Linq.Expressions.Expression<Func<User, bool>> AndCriteria(
            System.Linq.Expressions.Expression<Func<User, bool>> left,
            System.Linq.Expressions.Expression<Func<User, bool>> right)
        {
            var parameter = System.Linq.Expressions.Expression.Parameter(typeof(User), "u");
            var leftInvoked = System.Linq.Expressions.Expression.Invoke(left, parameter);
            var rightInvoked = System.Linq.Expressions.Expression.Invoke(right, parameter);
            var andExpression = System.Linq.Expressions.Expression.AndAlso(leftInvoked, rightInvoked);

            return System.Linq.Expressions.Expression.Lambda<Func<User, bool>>(andExpression, parameter);
        }
    }
}
