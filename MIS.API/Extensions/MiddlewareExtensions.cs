using Microsoft.AspNetCore.Builder;
using MIS.Common.Middleware;

namespace MIS.API.Extensions
{
    /// <summary>
    /// Extension methods for registering middleware
    /// </summary>
    public static class MiddlewareExtensions
    {
        /// <summary>
        /// Add Global Exception Handling Middleware
        /// This should be the first middleware in the pipeline
        /// </summary>
        public static IApplicationBuilder UseGlobalExceptionHandler(this IApplicationBuilder app)
        {
            app.UseMiddleware<GlobalExceptionMiddleware>();
            return app;
        }

        /// <summary>
        /// Add all authentication and authorization middleware in correct order
        /// </summary>
        public static IApplicationBuilder UseAuthenticationAndAuthorization(this IApplicationBuilder app)
        {
            // IMPORTANT: Order matters!
            // 1. Authentication must come before Authorization
            app.UseAuthentication();
            app.UseAuthorization();

            return app;
        }

        /// <summary>
        /// Configure the complete middleware pipeline for the application
        /// </summary>
        public static IApplicationBuilder UseApplicationMiddleware(this IApplicationBuilder app)
        {
            // 1. Global Exception Handler (should be first)
            app.UseGlobalExceptionHandler();

            // 2. HTTPS Redirection (optional, configure based on environment)
            app.UseHttpsRedirection();

            // 3. Static Files (if needed)
            app.UseStaticFiles();

            // 4. Routing
            app.UseRouting();

            // 5. CORS (if configured)
            // app.UseCors("AllowAll");

            // 6. Authentication & Authorization
            app.UseAuthenticationAndAuthorization();

            return app;
        }
    }
}