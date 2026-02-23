using MIS.Application.Common.Models;
using MIS.Application.DTOs.Permissions;
using MIS.Application.Specifications;
using MIS.Domain.Entities;
using System;
using System.Linq;

namespace MIS.Application.Specifications.PermissionSpecifications
{
    /// <summary>
    /// Permission search and filter specification
    /// Handles complex filtering, searching, sorting, and pagination for permissions
    /// Supports searching by: Name, Code
    /// Supports filtering by: Module, Code Pattern, Role/User assignments
    /// </summary>
    public class PermissionSearchSpecification : BaseSpecification<Permission, PermissionListItemDto>
    {
        public PermissionSearchSpecification(PermissionParameters parameters) : base(BuildCriteria(parameters))
        {
            // Set the selector to map Permission to PermissionListItemDto
            Selector = p => new PermissionListItemDto
            {
                Id = p.Id,
                Name = p.Name,
                Code = p.Code,
                ModuleId = p.ModuleId,
                ModuleName = p.Module.Name,
                ActionTypeId = p.ActionTypeId,
                ActionTypeName = p.ActionType.Name,
                RoleCount = p.RolePermissions != null ? p.RolePermissions.Count : 0,
                UserCount = p.UserPermissions != null ? p.UserPermissions.Count : 0
            };

            // Include related data
            AddInclude(p => p.Module);
            AddInclude(p => p.ActionType);
            AddInclude(p => p.RolePermissions);
            AddInclude(p => p.UserPermissions);

            // Apply pagination
            ApplyPaging(parameters.Skip, parameters.Take);

            // Apply sorting
            ApplySorting(parameters.SortBy, parameters.SortDescending);

            // Enable tracking only if needed
            TrackChanges = false;
        }

        /// <summary>
        /// Builds the criteria expression based on PermissionParameters
        /// Handles all filtering and searching logic
        /// </summary>
        private static System.Linq.Expressions.Expression<Func<Permission, bool>> BuildCriteria(PermissionParameters parameters)
        {
            // Start with a default predicate that matches all
            System.Linq.Expressions.Expression<Func<Permission, bool>> criteria = p => true;

            if ((parameters.ModuleId).HasValue)
            {
                criteria = AndCriteria(criteria, p => p.ModuleId == parameters.ModuleId);
            }

            // Filter by module name if specified
            if (!string.IsNullOrEmpty(parameters.Module))
            {
                var moduleName = parameters.Module.Trim().ToUpper();
                criteria = AndCriteria(criteria, p => p.Module.Name.ToUpper() == moduleName);
            }

            // Filter by code pattern if specified
            if (!string.IsNullOrEmpty(parameters.CodePattern))
            {
                var codePattern = parameters.CodePattern.Trim().ToUpper();
                criteria = AndCriteria(criteria, p => p.Code.ToUpper().Contains(codePattern));
            }

            // Filter by minimum role count if specified
            if (parameters.MinRoleCount.HasValue)
            {
                criteria = AndCriteria(criteria, p => p.RolePermissions.Count >= parameters.MinRoleCount.Value);
            }

            // Filter by minimum user count if specified
            if (parameters.MinUserCount.HasValue)
            {
                criteria = AndCriteria(criteria, p => p.UserPermissions.Count >= parameters.MinUserCount.Value);
            }

            // Search by SearchTerm - searches in name and code fields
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

        /// <summary>
        /// Applies sorting based on SortBy field and SortDescending flag
        /// </summary>
        private void ApplySorting(string sortBy, bool sortDescending)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                sortBy = "Code";
            }

            var sortLower = sortBy.ToLower();

            // Apply sorting using IQueryable LINQ methods
            if (sortDescending)
            {
                OrderByDescending = sortLower switch
                {
                    "name" => q => q.OrderByDescending(p => p.Name),
                    "module" => q => q.OrderByDescending(p => p.Module),
                    "rolecount" => q => q.OrderByDescending(p => p.RolePermissions.Count),
                    "usercount" => q => q.OrderByDescending(p => p.UserPermissions.Count),
                    _ => q => q.OrderByDescending(p => p.Code)
                };
            }
            else
            {
                OrderBy = sortLower switch
                {
                    "name" => q => q.OrderBy(p => p.Name),
                    "module" => q => q.OrderBy(p => p.Module),
                    "rolecount" => q => q.OrderBy(p => p.RolePermissions.Count),
                    "usercount" => q => q.OrderBy(p => p.UserPermissions.Count),
                    _ => q => q.OrderBy(p => p.Code)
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
        private void AddInclude(System.Linq.Expressions.Expression<Func<Permission, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }
    }
}
