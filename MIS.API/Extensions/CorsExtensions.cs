using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;

namespace MIS.API.Extensions
{
    /// <summary>
    /// Extension methods for CORS configuration
    /// </summary>
    public static class CorsExtensions
    {
        /// <summary>
        /// Add CORS with allow all origins (for development only)
        /// </summary>
        public static IServiceCollection AddCorsAllowAll(this IServiceCollection services)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowAll", builder =>
                {
                    builder.SetIsOriginAllowed(_ => true) // Matches any origin (development only)
                           .AllowAnyMethod()
                           .AllowAnyHeader()
                           .AllowCredentials(); // Required for HttpOnly cookies
                });
            });

            return services;
        }

        /// <summary>
        /// Add CORS with specific allowed origins
        /// </summary>
        public static IServiceCollection AddCorsWithOrigins(
            this IServiceCollection services,
            params string[] allowedOrigins)
        {
            services.AddCors(options =>
            {
                options.AddPolicy("AllowSpecificOrigins", builder =>
                {
                    builder.WithOrigins(allowedOrigins)
                           .AllowAnyMethod()
                           .AllowAnyHeader()
                           .AllowCredentials(); // Required for JWT cookies if using them
                });
            });

            return services;
        }

        /// <summary>
        /// Add CORS with custom configuration
        /// </summary>
        public static IServiceCollection AddCorsCustom(
            this IServiceCollection services,
            string policyName = "DefaultCorsPolicy")
        {
            services.AddCors(options =>
            {
                options.AddPolicy(policyName, builder =>
                {
                    // Configure as needed for your application
                    builder.WithOrigins(
                            "http://localhost:3000",  // React dev server
                            "http://localhost:4200",  // Angular dev server
                            "http://localhost:8080",  // Vue dev server
                            "https://yourdomain.com"  // Production domain
                        )
                        .WithMethods("GET", "POST", "PUT", "DELETE", "OPTIONS")
                        .WithHeaders("Authorization", "Content-Type", "Accept")
                        .AllowCredentials()
                        .SetIsOriginAllowedToAllowWildcardSubdomains(); // Allow *.yourdomain.com
                });
            });

            return services;
        }

        /// <summary>
        /// Use CORS with specified policy name
        /// </summary>
        public static IApplicationBuilder UseCustomCors(
            this IApplicationBuilder app,
            string policyName = "DefaultCorsPolicy")
        {
            app.UseCors(policyName);
            return app;
        }
    }
}