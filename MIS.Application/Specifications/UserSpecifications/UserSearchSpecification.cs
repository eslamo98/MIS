using MIS.Application.Common.Models;
using MIS.Application.DTOs.Users;
using MIS.Application.Specifications;
using MIS.Domain.Entities;
using System;
using System.Linq;

namespace MIS.Application.Specifications.UserSpecifications
{
    /// <summary>
    /// User search and filter specification
    /// Handles complex filtering, searching, sorting, and pagination for users
    /// Supports searching by: Username, Email, Nickname, Phone Number
    /// Supports filtering by: Active status, User Status, Date ranges, Role
    /// </summary>
    public class UserSearchSpecification : BaseSpecification<User, UserListItemDto>
    {
        public UserSearchSpecification(UserParameters parameters) : base(BuildCriteria(parameters))
        {
            // Set the selector to map User to UserListItemDto
            Selector = u => new UserListItemDto
            {
                Id = u.Id,
                UserName = u.UserName,
                Email = u.Email,
                Nickname = u.Nickname,
                IsActive = u.IsActive,
                Status = u.Status.ToString(),
                LastLogin = u.LastLogin,
                AvatarUrl = u.AvatarUrl,
                Description = u.Description,
                NationalId = u.NationalId,
                PhoneNumber = u.PhoneNumber,
                RoleCount = u.UserRoles != null ? u.UserRoles.Count : 0
            };

            // Include related data
            AddInclude(u => u.UserRoles);

            // Apply pagination
            ApplyPaging(parameters.Skip, parameters.Take);

            // Apply sorting
            ApplySorting(parameters.SortBy, parameters.SortDescending);

            // Enable tracking only if needed
            TrackChanges = false;
        }

        /// <summary>
        /// Builds the criteria expression based on UserParameters
        /// Handles all filtering and searching logic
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
                // Add one day to include the entire end date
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
            // This is the comprehensive search across username, email, nickname, phone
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
            // Combine using AND logic
            var parameter = System.Linq.Expressions.Expression.Parameter(typeof(User), "u");
            var leftInvoked = System.Linq.Expressions.Expression.Invoke(left, parameter);
            var rightInvoked = System.Linq.Expressions.Expression.Invoke(right, parameter);
            var andExpression = System.Linq.Expressions.Expression.AndAlso(leftInvoked, rightInvoked);

            return System.Linq.Expressions.Expression.Lambda<Func<User, bool>>(andExpression, parameter);
        }

        /// <summary>
        /// Applies sorting based on SortBy field and SortDescending flag
        /// </summary>
        private void ApplySorting(string sortBy, bool sortDescending)
        {
            if (string.IsNullOrWhiteSpace(sortBy))
            {
                sortBy = "UserName";
            }

            var sortLower = sortBy.ToLower();

            // Apply sorting using IQueryable LINQ methods
            if (sortDescending)
            {
                OrderByDescending = sortLower switch
                {
                    "email" => q => q.OrderByDescending(u => u.Email),
                    "nickname" => q => q.OrderByDescending(u => u.Nickname),
                    "lastlogin" => q => q.OrderByDescending(u => u.LastLogin),
                    "status" => q => q.OrderByDescending(u => u.Status),
                    "isactive" => q => q.OrderByDescending(u => u.IsActive),
                    "createdat" => q => q.OrderByDescending(u => u.CreatedAt),
                    _ => q => q.OrderByDescending(u => u.UserName)
                };
            }
            else
            {
                OrderBy = sortLower switch
                {
                    "email" => q => q.OrderBy(u => u.Email),
                    "nickname" => q => q.OrderBy(u => u.Nickname),
                    "lastlogin" => q => q.OrderBy(u => u.LastLogin),
                    "status" => q => q.OrderBy(u => u.Status),
                    "isactive" => q => q.OrderBy(u => u.IsActive),
                    "createdat" => q => q.OrderBy(u => u.CreatedAt),
                    _ => q => q.OrderBy(u => u.UserName)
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
        private void AddInclude(System.Linq.Expressions.Expression<Func<User, object>> includeExpression)
        {
            Includes.Add(includeExpression);
        }
    }
}
