using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.IdentityModel.Tokens;
using MIS.Common.Settings;
using System;
using System.Text;

namespace MIS.API.Extensions
{
    /// <summary>
    /// Extension methods for JWT configuration
    /// </summary>
    public static class JwtExtensions
    {
        /// <summary>
        /// Register JWT Settings from configuration
        /// </summary>
        public static IServiceCollection AddJwtSettings(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Bind and validate JWT settings
            var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();

            if (jwtSettings == null)
            {
                throw new InvalidOperationException("JwtSettings section is missing in configuration");
            }

            if (string.IsNullOrEmpty(jwtSettings.Secret))
            {
                throw new InvalidOperationException("JWT Secret is not configured");
            }

            if (jwtSettings.Secret.Length < 32)
            {
                throw new InvalidOperationException("JWT Secret must be at least 32 characters long");
            }

            // Register as singleton
            services.Configure<JwtSettings>(configuration.GetSection("JwtSettings"));

            return services;
        }

        /// <summary>
        /// Add JWT Authentication with Bearer scheme
        /// </summary>
        public static IServiceCollection AddJwtAuthentication(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Get JWT settings
            var jwtSettings = configuration.GetSection("JwtSettings").Get<JwtSettings>();

            if (jwtSettings == null)
            {
                throw new InvalidOperationException("JwtSettings section is missing in configuration");
            }

            // Configure Authentication
            services.AddAuthentication(options =>
            {
                options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
                options.DefaultScheme = JwtBearerDefaults.AuthenticationScheme;
            })
            .AddJwtBearer(options =>
            {
                options.SaveToken = true;
                options.RequireHttpsMetadata = false; // Set to true in production with HTTPS

                options.TokenValidationParameters = new TokenValidationParameters
                {
                    ValidateIssuer = jwtSettings.ValidateIssuer,
                    ValidateAudience = jwtSettings.ValidateAudience,
                    ValidateLifetime = jwtSettings.ValidateLifetime,
                    ValidateIssuerSigningKey = jwtSettings.ValidateIssuerSigningKey,
                    ValidIssuer = jwtSettings.Issuer,
                    ValidAudience = jwtSettings.Audience,
                    IssuerSigningKey = new SymmetricSecurityKey(
                        Encoding.UTF8.GetBytes(jwtSettings.Secret)),
                    ClockSkew = TimeSpan.Zero // No tolerance for token expiration
                };

                // Optional: Add custom event handlers
                options.Events = new JwtBearerEvents
                {
                    OnAuthenticationFailed = context =>
                    {
                        if (context.Exception.GetType() == typeof(SecurityTokenExpiredException))
                        {
                            context.Response.Headers.Add("Token-Expired", "true");
                        }
                        return System.Threading.Tasks.Task.CompletedTask;
                    },
                    OnChallenge = context =>
                    {
                        // You can customize the 401 response here if needed
                        return System.Threading.Tasks.Task.CompletedTask;
                    },
                    OnMessageReceived = context =>
                    {
                        // You can extract token from different sources if needed
                        // e.g., from query string for SignalR
                        var accessToken = context.Request.Query["access_token"];
                        if (!string.IsNullOrEmpty(accessToken))
                        {
                            context.Token = accessToken;
                        }
                        return System.Threading.Tasks.Task.CompletedTask;
                    }
                };
            });

            return services;
        }

        /// <summary>
        /// Add JWT Authentication and Authorization together
        /// </summary>
        public static IServiceCollection AddJwtAuthenticationWithAuthorization(
            this IServiceCollection services,
            IConfiguration configuration)
        {
            // Add JWT Authentication
            services.AddJwtAuthentication(configuration);

            // Add Authorization
            services.AddAuthorization(options =>
            {
                // Default policy requires authenticated user
                options.FallbackPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
                    .RequireAuthenticatedUser()
                    .Build();

                // You can add custom policies here
                // Example: Admin-only policy
                options.AddPolicy("AdminOnly", policy =>
                    policy.RequireRole("Admin"));

                // Example: Require specific permission
                options.AddPolicy("CanManageUsers", policy =>
                    policy.RequireClaim("permission", "users.manage"));

                // Example: Multiple roles
                options.AddPolicy("AdminOrManager", policy =>
                    policy.RequireRole("Admin", "Manager"));
            });

            return services;
        }
    }
}