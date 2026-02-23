using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc.Filters;
using MIS.Application.Interfaces.Services;
using MIS.Common.Exceptions;
using MIS.Common.Interfaces;
using System;
using System.Linq;

namespace MIS.API.Attributes
{
    // =========================================================================
    // BASE CLASS
    // All attributes inherit from this — keeps helper logic in one place
    // =========================================================================

    public abstract class BaseAuthorizationAttribute : Attribute, IAuthorizationFilter
    {
        public abstract void OnAuthorization(AuthorizationFilterContext context);

        /// <summary>Returns true when the endpoint/controller has [AllowAnonymous]</summary>
        protected static bool IsAnonymousAllowed(AuthorizationFilterContext context)
            => context.ActionDescriptor.EndpointMetadata
                      .OfType<AllowAnonymousAttribute>()
                      .Any();

        /// <summary>Resolves ICurrentUserService from the request DI scope</summary>
        protected static ICurrentUserService GetCurrentUser(AuthorizationFilterContext context)
            => context.HttpContext.RequestServices
                      .GetService(typeof(ICurrentUserService)) as ICurrentUserService
               ?? throw new InvalidOperationException(
                      "ICurrentUserService is not registered. Call services.AddAuthenticationServices()");

        /// <summary>Throws UnauthorizedException when the user is not authenticated</summary>
        protected static void EnsureAuthenticated(ICurrentUserService currentUser)
        {
            if (!currentUser.IsAuthenticated)
                throw new UnauthorizedException("You must be logged in to access this resource");
        }
    }

    // =========================================================================
    // PERMISSION ATTRIBUTES
    // =========================================================================

    /// <summary>
    /// Requires the user to have ONE specific permission.
    /// </summary>
    /// <example>
    /// [RequirePermission(Permissions.Users.Create)]
    /// </example>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequirePermissionAttribute : BaseAuthorizationAttribute
    {
        private readonly string _permission;

        public RequirePermissionAttribute(string permission)
        {
            _permission = permission;
        }

        public override void OnAuthorization(AuthorizationFilterContext context)
        {
            if (IsAnonymousAllowed(context)) return;

            var currentUser = GetCurrentUser(context);
            EnsureAuthenticated(currentUser);

            if (!currentUser.HasPermission(_permission))
                throw new ForbiddenException(
                    $"Missing required permission: '{_permission}'");
        }
    }

    /// <summary>
    /// Requires the user to have ALL permissions in the list (AND logic).
    /// </summary>
    /// <example>
    /// [RequireAllPermissions(Permissions.Users.Create, Permissions.Users.Update)]
    /// </example>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequireAllPermissionsAttribute : BaseAuthorizationAttribute
    {
        private readonly string[] _permissions;

        public RequireAllPermissionsAttribute(params string[] permissions)
        {
            _permissions = permissions;
        }

        public override void OnAuthorization(AuthorizationFilterContext context)
        {
            if (IsAnonymousAllowed(context)) return;

            var currentUser = GetCurrentUser(context);
            EnsureAuthenticated(currentUser);

            var missing = _permissions
                .Where(p => !currentUser.HasPermission(p))
                .ToArray();

            if (missing.Any())
                throw new ForbiddenException(
                    $"Missing required permissions: {string.Join(", ", missing.Select(p => $"'{p}'"))}");
        }
    }

    /// <summary>
    /// Requires the user to have AT LEAST ONE permission from the list (OR logic).
    /// </summary>
    /// <example>
    /// [RequireAnyPermission(Permissions.Users.Create, Permissions.Users.Update)]
    /// </example>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequireAnyPermissionAttribute : BaseAuthorizationAttribute
    {
        private readonly string[] _permissions;

        public RequireAnyPermissionAttribute(params string[] permissions)
        {
            _permissions = permissions;
        }

        public override void OnAuthorization(AuthorizationFilterContext context)
        {
            if (IsAnonymousAllowed(context)) return;

            var currentUser = GetCurrentUser(context);
            EnsureAuthenticated(currentUser);

            if (!_permissions.Any(p => currentUser.HasPermission(p)))
                throw new ForbiddenException(
                    $"Requires at least one of: {string.Join(", ", _permissions.Select(p => $"'{p}'"))}");
        }
    }

    // =========================================================================
    // ROLE ATTRIBUTES
    // =========================================================================

    /// <summary>
    /// Requires the user to have ONE specific role.
    /// Prefer the built-in [Authorize(Roles = "...")] for simple cases.
    /// Use this when you need typed ForbiddenException instead of a 403 result.
    /// </summary>
    /// <example>
    /// [RequireRole(Roles.Admin)]
    /// </example>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequireRoleAttribute : BaseAuthorizationAttribute
    {
        private readonly string _role;

        public RequireRoleAttribute(string role)
        {
            _role = role;
        }

        public override void OnAuthorization(AuthorizationFilterContext context)
        {
            if (IsAnonymousAllowed(context)) return;

            var currentUser = GetCurrentUser(context);
            EnsureAuthenticated(currentUser);

            if (!currentUser.HasRole(_role))
                throw new ForbiddenException(
                    $"Role '{_role}' is required to access this resource");
        }
    }

    /// <summary>
    /// Requires the user to have ALL roles in the list (AND logic).
    /// </summary>
    /// <example>
    /// [RequireAllRoles(Roles.Admin, Roles.Manager)]
    /// </example>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequireAllRolesAttribute : BaseAuthorizationAttribute
    {
        private readonly string[] _roles;

        public RequireAllRolesAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public override void OnAuthorization(AuthorizationFilterContext context)
        {
            if (IsAnonymousAllowed(context)) return;

            var currentUser = GetCurrentUser(context);
            EnsureAuthenticated(currentUser);

            var missing = _roles
                .Where(r => !currentUser.HasRole(r))
                .ToArray();

            if (missing.Any())
                throw new ForbiddenException(
                    $"Missing required roles: {string.Join(", ", missing.Select(r => $"'{r}'"))}");
        }
    }

    /// <summary>
    /// Requires the user to have AT LEAST ONE role from the list (OR logic).
    /// </summary>
    /// <example>
    /// [RequireAnyRole(Roles.Admin, Roles.Manager, Roles.SuperAdmin)]
    /// </example>
    [AttributeUsage(AttributeTargets.Class | AttributeTargets.Method, AllowMultiple = true)]
    public class RequireAnyRoleAttribute : BaseAuthorizationAttribute
    {
        private readonly string[] _roles;

        public RequireAnyRoleAttribute(params string[] roles)
        {
            _roles = roles;
        }

        public override void OnAuthorization(AuthorizationFilterContext context)
        {
            if (IsAnonymousAllowed(context)) return;

            var currentUser = GetCurrentUser(context);
            EnsureAuthenticated(currentUser);

            if (!_roles.Any(r => currentUser.HasRole(r)))
                throw new ForbiddenException(
                    $"Requires at least one of these roles: {string.Join(", ", _roles.Select(r => $"'{r}'"))}");
        }
    }
}