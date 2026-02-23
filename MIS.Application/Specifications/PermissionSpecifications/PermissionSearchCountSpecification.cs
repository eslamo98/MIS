using MIS.Application.Common.Models;
using MIS.Application.Specifications;
using MIS.Domain.Entities;
using System;
using System.Linq;

namespace MIS.Application.Specifications.PermissionSpecifications
{
    /// <summary>
    /// Permission count specification for pagination
    /// Same filtering as PermissionSearchSpecification but without pagination and ordering
    /// Used to get the total count of matching records
    /// </summary>
    public class PermissionSearchCountSpecification : BaseSpecification<Permission, int>
    {
        public PermissionSearchCountSpecification(PermissionParameters parameters) : base(BuildCriteria(parameters))
        {
            Selector = p => 1;
            IsPagingEnabled = false;
        }

        /// <summary>
        /// Builds the exact same criteria as PermissionSearchSpecification
        /// </summary>
        private static System.Linq.Expressions.Expression<Func<Permission, bool>> BuildCriteria(PermissionParameters parameters)
        {
            System.Linq.Expressions.Expression<Func<Permission, bool>> criteria = p => true;

            if (!string.IsNullOrEmpty(parameters.Module))
            {
                var moduleName = parameters.Module.Trim().ToUpper();
                criteria = AndCriteria(criteria, p => p.Module.Name.ToUpper() == moduleName);
            }

            if (!string.IsNullOrEmpty(parameters.CodePattern))
            {
                var codePattern = parameters.CodePattern.Trim().ToUpper();
                criteria = AndCriteria(criteria, p => p.Code.ToUpper().Contains(codePattern));
            }

            if (parameters.MinRoleCount.HasValue)
            {
                criteria = AndCriteria(criteria, p => p.RolePermissions.Count >= parameters.MinRoleCount.Value);
            }

            if (parameters.MinUserCount.HasValue)
            {
                criteria = AndCriteria(criteria, p => p.UserPermissions.Count >= parameters.MinUserCount.Value);
            }

            if (!string.IsNullOrEmpty(parameters.SearchTerm))
            {
                var searchTerm = parameters.SearchTerm.Trim().ToLower();
                criteria = AndCriteria(criteria, p =>
                    p.Name.ToLower().Contains(searchTerm) ||
                    p.Code.ToLower().Contains(searchTerm)
                );
            }

            return criteria;
        }

        /// <summary>
        /// Helper method to combine two predicates with AND logic
        /// </summary>
        private static System.Linq.Expressions.Expression<Func<Permission, bool>> AndCriteria(
            System.Linq.Expressions.Expression<Func<Permission, bool>> left,
            System.Linq.Expressions.Expression<Func<Permission, bool>> right)
        {
            var parameter = System.Linq.Expressions.Expression.Parameter(typeof(Permission), "p");
            var leftInvoked = System.Linq.Expressions.Expression.Invoke(left, parameter);
            var rightInvoked = System.Linq.Expressions.Expression.Invoke(right, parameter);
            var andExpression = System.Linq.Expressions.Expression.AndAlso(leftInvoked, rightInvoked);

            return System.Linq.Expressions.Expression.Lambda<Func<Permission, bool>>(andExpression, parameter);
        }
    }
}
