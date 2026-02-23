using MIS.Application.Common.Models;
using MIS.Application.Specifications;
using MIS.Domain.Entities;
using System;
using System.Linq;

namespace MIS.Application.Specifications.RoleSpecifications
{
    /// <summary>
    /// Role count specification for pagination
    /// Same filtering as RoleSearchSpecification but without pagination and ordering
    /// Used to get the total count of matching records
    /// </summary>
    public class RoleSearchCountSpecification : BaseSpecification<Role, int>
    {
        public RoleSearchCountSpecification(RoleParameters parameters) : base(BuildCriteria(parameters))
        {
            Selector = r => 1;
            IsPagingEnabled = false;
        }

        /// <summary>
        /// Builds the exact same criteria as RoleSearchSpecification
        /// </summary>
        private static System.Linq.Expressions.Expression<Func<Role, bool>> BuildCriteria(RoleParameters parameters)
        {
            System.Linq.Expressions.Expression<Func<Role, bool>> criteria = r => true;

            if (parameters.MinPermissionCount.HasValue)
            {
                criteria = AndCriteria(criteria, r => r.RolePermissions.Count >= parameters.MinPermissionCount.Value);
            }

            if (parameters.MinUserCount.HasValue)
            {
                criteria = AndCriteria(criteria, r => r.UserRoles.Count >= parameters.MinUserCount.Value);
            }

            if (!string.IsNullOrEmpty(parameters.HasPermissionCode))
            {
                var permCode = parameters.HasPermissionCode.Trim().ToUpper();
                criteria = AndCriteria(criteria, 
                    r => r.RolePermissions.Any(rp => rp.Permission.Code.ToUpper() == permCode));
            }

            if (!string.IsNullOrEmpty(parameters.SearchTerm))
            {
                var searchTerm = parameters.SearchTerm.Trim().ToLower();
                criteria = AndCriteria(criteria, r =>
                    r.Name.ToLower().Contains(searchTerm)
                );
            }

            return criteria;
        }

        /// <summary>
        /// Helper method to combine two predicates with AND logic
        /// </summary>
        private static System.Linq.Expressions.Expression<Func<Role, bool>> AndCriteria(
            System.Linq.Expressions.Expression<Func<Role, bool>> left,
            System.Linq.Expressions.Expression<Func<Role, bool>> right)
        {
            var parameter = System.Linq.Expressions.Expression.Parameter(typeof(Role), "r");
            var leftInvoked = System.Linq.Expressions.Expression.Invoke(left, parameter);
            var rightInvoked = System.Linq.Expressions.Expression.Invoke(right, parameter);
            var andExpression = System.Linq.Expressions.Expression.AndAlso(leftInvoked, rightInvoked);

            return System.Linq.Expressions.Expression.Lambda<Func<Role, bool>>(andExpression, parameter);
        }
    }
}
