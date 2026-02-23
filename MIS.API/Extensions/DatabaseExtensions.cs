using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using MIS.Application.Interfaces;
using MIS.Infrastructure.Repositories;
using System;

namespace MIS.API.Extensions
{
    /// <summary>
    /// Extension methods for database configuration
    /// </summary>
    public static class DatabaseExtensions
    {
        /// <summary>
        /// Add DbContext with SQL Server
        /// </summary>
        public static IServiceCollection AddDatabaseContext<TContext>(
            this IServiceCollection services,
            IConfiguration configuration,
            string connectionStringName = "DefaultConnection")
            where TContext : DbContext
        {
            var connectionString = configuration.GetConnectionString(connectionStringName);

            if (string.IsNullOrEmpty(connectionString))
            {
                throw new InvalidOperationException($"Connection string '{connectionStringName}' not found in configuration");
            }

            services.AddDbContext<TContext>(options =>
            {
                options.UseSqlServer(connectionString, sqlOptions =>
                {
                    // Enable retry on failure
                    //sqlOptions.EnableRetryOnFailure(
                    //    maxRetryCount: 3,
                    //    maxRetryDelay: TimeSpan.FromSeconds(30),
                    //    errorNumbersToAdd: null);

                    //// Set command timeout (optional)
                    //sqlOptions.CommandTimeout(30);
                });

                // Enable sensitive data logging in development (optional)
                // options.EnableSensitiveDataLogging();

                // Enable detailed errors in development (optional)
                // options.EnableDetailedErrors();
            });

            // Register DbContext as the generic DbContext for UnitOfWork
            services.AddScoped<DbContext>(provider => provider.GetRequiredService<TContext>());

            return services;
        }

        /// <summary>
        /// Add Unit of Work and Generic Repository pattern
        /// </summary>
        public static IServiceCollection AddRepositoryPattern(this IServiceCollection services)
        {
            // Register Unit of Work
            services.AddScoped<IUnitOfWork, UnitOfWork>();

            // Register Generic Repository (if you have a separate interface)
            // services.AddScoped(typeof(IGenericRepository<>), typeof(GenericRepository<>));

            return services;
        }

        /// <summary>
        /// Add database with repositories (combines DbContext and Repository pattern)
        /// </summary>
        public static IServiceCollection AddDatabaseWithRepositories<TContext>(
            this IServiceCollection services,
            IConfiguration configuration,
            string connectionStringName = "DefaultConnection")
            where TContext : DbContext
        {
            // Add DbContext
            services.AddDatabaseContext<TContext>(configuration, connectionStringName);

            // Add Repository Pattern
            services.AddRepositoryPattern();

            return services;
        }
    }
}