using MIS.Application.Common.Models;
using MIS.Application.DTOs.Roles;
using MIS.Application.Specifications;
using MIS.Domain.Entities;
using System;
using System.Linq;

namespace MIS.Application.Specifications.RoleSpecifications
{
    /// <summary>
    /// Role search and filter specification
    /// Handles complex filtering, searching, sorting, and pagination for roles
    /// Supports searching by: Name
    /// Supports filtering by: Permission count, User count, Specific permissions
    /// </summary>
    public class RoleSearchSpecification : BaseSpecification<Role, RoleListItemDto>
    {
        public RoleSearchSpecification(RoleParameters parameters) : base(BuildCriteria(parameters))
        {
            // Set the selector to map Role to RoleListItemDto
            Selector = r => new RoleListItemDto
            {
                Id = r.Id,
                Name = r.Name,
                PermissionCount = r.RolePermissions != null ? r.RolePermissions.Count : 0,
                UserCount = r.UserRoles != null ? r.UserRoles.Count : 0
            };

            // Include related data
            AddInclude(r => r.RolePermissions);
            AddInclude(r => r.UserRoles);

            // Apply pagination
            ApplyPaging(parameters.Skip, parameters.Take);

            // Apply sorting
            ApplySorting(parameters.SortBy, parameters.SortDescending);

            // Enable tracking only if needed
            TrackChanges = false;
        }

        /// <summary>
        /// Builds the criteria expression based on RoleParameters
        /// Handles all filtering and searching logic
        /// </summary>
        private static System.Linq.Expressions.Expression<Func<Role, bool>> BuildCriteria(RoleParameters parameters)
        {
            // Start with a default predicate that matches all
            System.Linq.Expressions.Expression<Func<Role, bool>> criteria = r => true;

            // Filter by minimum permission count if specified
            if (parameters.MinPermissionCount.HasValue)
            {
                criteria = AndCriteria(criteria, r => r.RolePermissions.Count >= parameters.MinPermissionCount.Value);
            }

            // Filter by minimum user count if specified
            if (parameters.MinUserCount.HasValue)
            {
                criteria = AndCriteria(criteria, r => r.UserRoles.Count >= parameters.MinUserCount.Value);
            }

            // Filter by specific permission code if specified
            if (!string.IsNullOrEmpty(parameters.HasPermissionCode))
            {
                var permCode = parameters.HasPermissionCode.Trim().ToUpper();
                criteria = AndCriteria(criteria, 
                    r => r.RolePermissions.Any(rp => rp.Permission.Code.ToUpper() == permCode));
            }

            // Search by SearchTerm - searches in role name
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

        /// <summary>
        /// Applies sorting based on SortBy field and SortDescending flag
        /// </summary>
        private void ApplySorting(string sortBy, bool sortDescending)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                sortBy = "Name";
            }

            var sortLower = sortBy.ToLower();

            // Apply sorting using IQueryable LINQ methods
            if (sortDescending)
            {
                OrderByDescending = sortLower switch
                {
                    "permissioncount" => q => q.OrderByDescending(r => r.RolePermissions.Count),
                    "usercount" => q => q.OrderByDescending(r => r.UserRoles.Count),
                    _ => q => q.OrderByDescending(r => r.Name)
                };
            }
            else
            {
                OrderBy = sortLower switch
                {
                    "permissioncount" => q => q.OrderBy(r => r.RolePermissions.Count),
                    "usercount" => q => q.OrderBy(r => r.UserRoles.Count),
                    _ => q => q.OrderBy(r => r.Name)
                };
            }
        }

        /// <summary>
        /// Applies pagination to the specification
        /// </summary>
        private void ApplyPaging(int skip, int take)
        {
            Skip = skip;
            Take = take;
            IsPagingEnabled = true;
        }

        /// <summary>
        /// Adds an Include expression for eager loading related data
        /// </summary>
        private void AddInclude(System.Linq.Expressions.Expression<Func<Role, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }
    }
}
